using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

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
    [SerializeField] private UnityEngine.UI.Button continueButton;

    [Header("Player Setup")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private string playerSpawnPointName = "PlayerSpawnPoint";

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        UpdateContinueButton();
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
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

    public void StartNewGame()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager tidak ditemukan!");
            return;
        }

        SaveManager.Instance.DeleteSave();

        SceneManager.LoadScene(firstGameplayScene);
    }

    public void ContinueGame()
    {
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

        StartCoroutine(LoadContinueScene(lastArea));
    }

    private IEnumerator LoadContinueScene(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }

        // Check whether a Player already exists.
        if (PlayerController.Instance == null)
        {
            GameObject spawnPoint = GameObject.Find(playerSpawnPointName);

            Vector3 spawnPosition = spawnPoint != null
                ? spawnPoint.transform.position
                : Vector3.zero;

            Instantiate(playerPrefab, spawnPosition, Quaternion.identity);

            Debug.Log("Player berhasil dibuat dari Prefab!");
        }
        else
        {
            Debug.Log("Player sudah tersedia.");
        }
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
}