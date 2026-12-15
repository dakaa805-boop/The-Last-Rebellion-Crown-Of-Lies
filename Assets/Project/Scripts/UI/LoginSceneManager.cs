using System;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Authentication.PlayerAccounts;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginSceneManager : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private Canvas loginCanvas;
    private TMP_InputField usernameInput;
    private TMP_InputField passwordInput;
    private TMP_Text statusText;
    private bool servicesReady;
    private bool handlingSignIn;
    private string localConflictJson;
    private string cloudConflictJson;

    private void Start()
    {
        BuildLoginUI();
        _ = InitializeServicesAsync();
    }

    private void OnDestroy()
    {
        if (servicesReady)
            PlayerAccountService.Instance.SignedIn -= HandlePlayerAccountSignedIn;
    }

    private void BuildLoginUI()
    {
        loginCanvas = GetComponent<Canvas>();
        if (loginCanvas == null)
            loginCanvas = FindAnyObjectByType<Canvas>();
        if (loginCanvas == null)
        {
            Debug.LogError("Login scene needs a Canvas.");
            return;
        }

        Transform oldPanel = loginCanvas.transform.Find("Panel");
        if (oldPanel != null)
            oldPanel.gameObject.SetActive(false);

        loginCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        loginCanvas.sortingOrder = 100;

        GameObject background = new GameObject("LoginScreen", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(loginCanvas.transform, false);
        RectTransform backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = new Color(0.035f, 0.045f, 0.07f, 0.98f);

        CreateText("Title", "THE LAST REBELLION", 42, new Vector2(0, 300), new Vector2(780, 68));
        CreateText("Subtitle", "Masuk untuk menyimpan dan melanjutkan progres", 21, new Vector2(0, 252), new Vector2(780, 42));
        CreateButton("UnityAccountButton", "MASUK DENGAN EMAIL / GOOGLE", new Vector2(0, 174), new Vector2(540, 62), SignInWithUnityPlayerAccount);
        CreateText("OnlineHint", "Login online dibuka melalui halaman akun Unity", 16, new Vector2(0, 127), new Vector2(700, 32));
        CreateText("Divider", "— AKUN LOKAL / OFFLINE —", 17, new Vector2(0, 74), new Vector2(700, 34));

        usernameInput = CreateInput("Username", "Nama akun lokal", false, new Vector2(0, 17));
        passwordInput = CreateInput("Password", "Password lokal", true, new Vector2(0, -55));
        CreateButton("OfflineLoginButton", "MASUK LOKAL", new Vector2(-140, -132), new Vector2(240, 54), LoginLocally);
        CreateButton("OfflineRegisterButton", "BUAT AKUN LOKAL", new Vector2(140, -132), new Vector2(240, 54), RegisterLocally);
        statusText = CreateText("Status", "Menghubungkan layanan online…", 17, new Vector2(0, -202), new Vector2(820, 48));
        CreateText("OfflineHint", "Akun lokal tersimpan hanya di perangkat ini dan tidak disinkronkan.", 14, new Vector2(0, -270), new Vector2(820, 34));
    }

    private async Task InitializeServicesAsync()
    {
        try
        {
            await UnityServices.InitializeAsync();
            servicesReady = true;
            PlayerAccountService.Instance.SignedIn += HandlePlayerAccountSignedIn;

            if (AuthenticationService.Instance.SessionTokenExists)
            {
                SetStatus("Memulihkan sesi akun…");
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                await FinishOnlineSignInAsync();
                return;
            }

            SetStatus("Layanan online siap. Pilih login email/Google atau akun lokal.");
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Unity services are unavailable: " + exception.Message);
            SetStatus("Mode online belum siap. Anda masih bisa masuk dengan akun lokal.");
        }
    }

    private async void SignInWithUnityPlayerAccount()
    {
        if (!servicesReady)
        {
            SetStatus("Layanan online belum siap. Periksa koneksi atau gunakan akun lokal.");
            return;
        }

        if (handlingSignIn)
            return;

        try
        {
            SetStatus("Membuka login akun Unity…");
            if (PlayerAccountService.Instance.IsSignedIn)
            {
                await HandlePlayerAccountSignInAsync();
                return;
            }

            await PlayerAccountService.Instance.StartSignInAsync();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Unity Player Account sign-in failed: " + exception.Message);
            SetStatus("Login online gagal atau dibatalkan. Anda bisa mencoba lagi atau masuk lokal.");
        }
    }

    private async void HandlePlayerAccountSignedIn()
    {
        await HandlePlayerAccountSignInAsync();
    }

    private async Task HandlePlayerAccountSignInAsync()
    {
        if (handlingSignIn)
            return;

        handlingSignIn = true;
        try
        {
            SetStatus("Memverifikasi akun…");
            if (AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.LinkWithUnityAsync(PlayerAccountService.Instance.AccessToken);
            else
                await AuthenticationService.Instance.SignInWithUnityAsync(PlayerAccountService.Instance.AccessToken);

            await FinishOnlineSignInAsync();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Unity Authentication failed: " + exception.Message);
            SetStatus("Akun tidak dapat diverifikasi. Coba lagi atau masuk lokal.");
        }
        finally
        {
            handlingSignIn = false;
        }
    }

    private async Task FinishOnlineSignInAsync()
    {
        AccountDatabase.ActivateUnityAccount(AuthenticationService.Instance.PlayerId);
        UnityCloudSaveSync.DisableWrites();
        SetStatus("Memuat progres cloud…");

        MigrateLegacyLocalSave();
        UnityCloudSaveSync.LoadResult cloud = await UnityCloudSaveSync.LoadAsync();
        if (cloud.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(cloud.Json))
            {
                string localPath = SaveManager.CurrentSavePath;
                if (File.Exists(localPath))
                {
                    string localJson = File.ReadAllText(localPath);
                    if (!string.Equals(localJson, cloud.Json, StringComparison.Ordinal))
                    {
                        ShowSaveConflict(localJson, cloud.Json);
                        return;
                    }
                }

                if (SaveManager.ImportCloudSave(cloud.Json))
                    UnityCloudSaveSync.EnableWrites();
                else
                    SetStatus("Save cloud rusak; progres lokal tetap tersedia.");
            }
            else
            {
                UnityCloudSaveSync.EnableWrites();
                string localPath = SaveManager.CurrentSavePath;
                if (File.Exists(localPath))
                    await UnityCloudSaveSync.SaveAsync(File.ReadAllText(localPath));
            }
        }
        else
        {
            SetStatus("Login berhasil; cloud belum terjangkau. Progres lokal tetap aktif.");
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ShowSaveConflict(string localJson, string cloudJson)
    {
        localConflictJson = localJson;
        cloudConflictJson = cloudJson;

        Transform loginScreen = loginCanvas.transform.Find("LoginScreen");
        if (loginScreen != null)
            loginScreen.gameObject.SetActive(false);

        GameObject conflictPanel = new GameObject("SaveConflictScreen", typeof(RectTransform), typeof(Image));
        conflictPanel.transform.SetParent(loginCanvas.transform, false);
        RectTransform panelRect = conflictPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        conflictPanel.GetComponent<Image>().color = new Color(0.035f, 0.045f, 0.07f, 0.98f);

        CreateText(conflictPanel.transform, "ConflictTitle", "SAVE BERBEDA DITEMUKAN", 34, new Vector2(0, 105), new Vector2(800, 60));
        CreateText(conflictPanel.transform, "ConflictMessage", "Pilih progres cloud atau progres di perangkat ini. Keduanya tidak akan digabung.", 20, new Vector2(0, 45), new Vector2(850, 74));
        CreateButton(conflictPanel.transform, "UseCloudSave", "GUNAKAN SAVE CLOUD", new Vector2(0, -35), new Vector2(450, 58), UseCloudSave);
        CreateButton(conflictPanel.transform, "UseLocalSave", "GUNAKAN SAVE PERANGKAT INI", new Vector2(0, -110), new Vector2(450, 58), UseLocalSave);
        CreateText(conflictPanel.transform, "ConflictHint", "Pilihan perangkat ini akan menggantikan save cloud.", 16, new Vector2(0, -185), new Vector2(800, 40));
    }

    private void UseCloudSave()
    {
        if (!SaveManager.ImportCloudSave(cloudConflictJson))
        {
            SetStatus("Save cloud tidak valid; tidak ada progres yang diganti.");
            return;
        }

        UnityCloudSaveSync.EnableWrites();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private async void UseLocalSave()
    {
        UnityCloudSaveSync.EnableWrites();
        await UnityCloudSaveSync.SaveAsync(localConflictJson);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void MigrateLegacyLocalSave()
    {
        string legacyPath = Path.Combine(Application.persistentDataPath, "crown_of_ashes_save.json");
        string accountPath = SaveManager.CurrentSavePath;
        if (File.Exists(accountPath) || !File.Exists(legacyPath))
            return;

        try
        {
            File.Copy(legacyPath, accountPath, false);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Legacy local save could not be copied: " + exception.Message);
        }
    }

    private void LoginLocally()
    {
        bool success = AccountDatabase.Login(usernameInput.text, passwordInput.text, out string message);
        FinishLocalSignIn(success, message);
    }

    private void RegisterLocally()
    {
        bool success = AccountDatabase.Register(usernameInput.text, passwordInput.text, out string message);
        FinishLocalSignIn(success, message);
    }

    private void FinishLocalSignIn(bool success, string message)
    {
        SetStatus(message);
        if (success)
            SceneManager.LoadScene(mainMenuSceneName);
    }

    private TMP_Text CreateText(string objectName, string value, float size, Vector2 position, Vector2 dimensions)
    {
        return CreateText(loginCanvas.transform.Find("LoginScreen"), objectName, value, size, position, dimensions);
    }

    private TMP_Text CreateText(Transform parent, string objectName, string value, float size, Vector2 position, Vector2 dimensions)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }

    private TMP_InputField CreateInput(string objectName, string placeholder, bool password, Vector2 position)
    {
        GameObject inputObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
        inputObject.transform.SetParent(loginCanvas.transform.Find("LoginScreen"), false);
        RectTransform rect = inputObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(500, 56);
        Image image = inputObject.GetComponent<Image>();
        image.color = new Color(0.13f, 0.15f, 0.2f, 1);

        TMP_Text valueText = CreateChildText(inputObject.transform, "Value", "", 21, Color.white);
        TMP_Text placeholderText = CreateChildText(inputObject.transform, "Placeholder", placeholder, 18, new Color(0.7f, 0.72f, 0.77f, 1));
        ConfigureInputTextRect(valueText.rectTransform);
        ConfigureInputTextRect(placeholderText.rectTransform);

        TMP_InputField field = inputObject.GetComponent<TMP_InputField>();
        field.textComponent = valueText;
        field.placeholder = placeholderText;
        field.targetGraphic = image;
        field.lineType = TMP_InputField.LineType.SingleLine;
        field.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
        return field;
    }

    private static void ConfigureInputTextRect(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(15, 4);
        rect.offsetMax = new Vector2(-15, -4);
    }

    private TMP_Text CreateChildText(Transform parent, string objectName, string value, float size, Color color)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        return text;
    }

    private void CreateButton(string objectName, string label, Vector2 position, Vector2 dimensions, Action callback)
    {
        CreateButton(loginCanvas.transform.Find("LoginScreen"), objectName, label, position, dimensions, callback);
    }

    private void CreateButton(Transform parent, string objectName, string label, Vector2 position, Vector2 dimensions, Action callback)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.63f, 0.42f, 0.16f, 1);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => callback());

        TMP_Text text = CreateChildText(buttonObject.transform, "Label", label, 19, Color.white);
        text.alignment = TextAlignmentOptions.Center;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;
    }

    private void SetStatus(string value)
    {
        if (statusText != null)
            statusText.text = value;
    }
}
