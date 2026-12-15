using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Audio Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    [Header("Game Settings")]
    [SerializeField] private string firstGameplayScene = "ForsakenWoods";
    [SerializeField] private string firstQuestID = "QUEST_001";
    [SerializeField] private string loginSceneName = "Login";
    [SerializeField] private UnityEngine.UI.Button continueButton;

    [Header("Player Setup")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private string playerSpawnPointName = "PlayerSpawnPoint";

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (!RequireLogin())
            return;

        UpdateContinueButton();
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void SetMasterVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMasterVolume(value);
    }

    public void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    public void SetSFXVolume(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }

    public async void StartNewGame()
    {
        if (!RequireLogin()) return;
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager tidak ditemukan!");
            return;
        }

        SaveManager.Instance.DeleteSave();

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.ResetForNewGame();
            QuestManager.Instance.AcceptQuestByID(firstQuestID);
        }
        if (StoryManager.Instance != null)
            StoryManager.Instance.ResetForNewGame();

        if (AccountDatabase.IsUnityAccount)
            await UnityCloudSaveSync.DeleteAsync();

        if (GameBootstrapper.Instance != null)
            GameBootstrapper.Instance.BeginNewGame(firstGameplayScene, playerPrefab, playerSpawnPointName);
        else
            Debug.LogError("GameBootstrapper tidak ditemukan!");
    }

    public void ContinueGame()
    {
        if (!RequireLogin()) return;
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager tidak ditemukan!");
            return;
        }

        if (SaveManager.Instance.Data == null ||
            SaveManager.Instance.Data.areaProgress == null)
        {
            Debug.LogWarning("Save data belum tersedia!");
            return;
        }

        string lastArea =
            SaveManager.Instance.Data.areaProgress.lastVisitedArea;

        if (string.IsNullOrEmpty(lastArea))
        {
            Debug.LogWarning("Belum ada save untuk dilanjutkan!");
            return;
        }

        if (playerPrefab == null)
        {
            Debug.LogError("Player Prefab belum di-assign!");
            return;
        }

        if (GameBootstrapper.Instance != null)
            GameBootstrapper.Instance.BeginContinueGame(lastArea, playerPrefab, playerSpawnPointName);
        else
            Debug.LogError("GameBootstrapper tidak ditemukan!");
    }

    private void UpdateContinueButton()
    {
        if (continueButton == null ||
            SaveManager.Instance == null)
            return;

        string lastArea =
            SaveManager.Instance.Data.areaProgress.lastVisitedArea;

        continueButton.interactable =
            !string.IsNullOrEmpty(lastArea);
    }

    private bool RequireLogin()
    {
        if (!string.IsNullOrEmpty(AccountDatabase.CurrentUsername))
            return true;

        SceneManager.LoadScene(loginSceneName);
        return false;
    }
}
