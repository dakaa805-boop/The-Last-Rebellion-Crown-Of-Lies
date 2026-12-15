
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoginUI : MonoBehaviour
{
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;

    [Header("Buttons")]
    [SerializeField] private Button loginButton;
    [SerializeField] private Button googleLoginButton;
    [SerializeField] private Button registerButton;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        loginButton.onClick.AddListener(OnLoginClicked);
        googleLoginButton.onClick.AddListener(OnGoogleLoginClicked);
        registerButton.onClick.AddListener(OnRegisterClicked);
    }

    private void OnDestroy()
    {
        if (loginButton != null)
            loginButton.onClick.RemoveListener(OnLoginClicked);

        if (googleLoginButton != null)
            googleLoginButton.onClick.RemoveListener(OnGoogleLoginClicked);

        if (registerButton != null)
            registerButton.onClick.RemoveListener(OnRegisterClicked);
    }

    private void OnLoginClicked()
    {
        string email = emailInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password))
        {
            SetStatus("Please enter your email and password.");
            return;
        }

        if (AuthManager.Instance == null)
        {
            SetStatus("Authentication system unavailable.");
            Debug.LogError("[LoginUI] AuthManager not found!");
            return;
        }

        SetLoading(true);
        SetStatus("Signing in...");

        AuthManager.Instance.Login(
            email,
            password,
            (success, message) =>
            {
                SetLoading(false);
                SetStatus(message);

                if (success)
                {
                    Debug.Log("[LoginUI] Login successful!");

                    SceneManager.LoadScene(mainMenuSceneName);
                }
                else
                {
                    Debug.LogWarning("[LoginUI] Login failed: " + message);
                }
            }
        );
    }

    private void OnGoogleLoginClicked()
    {
        SetStatus("Google Sign-In is not implemented yet.");
    }

    private void OnRegisterClicked()
    {
        SceneManager.LoadScene("RegisterScene");
    }   

    private void SetLoading(bool loading)
    {
        loginButton.interactable = !loading;
        googleLoginButton.interactable = !loading;
        registerButton.interactable = !loading;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
