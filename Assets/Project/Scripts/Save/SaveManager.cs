
using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private SaveData saveData;
    [SerializeField, Min(15f)] private float autosaveIntervalSeconds = 60f;

    public static string CurrentSavePath => Path.Combine(
        Application.persistentDataPath,
        (string.IsNullOrEmpty(AccountDatabase.CurrentUsername)
            ? "crown_of_ashes_save.json"
            : "save_" + AccountDatabase.CurrentUsername + ".json"));

    private string SavePath => CurrentSavePath;

    public SaveData Data
    {
        get
        {
            EnsureData();
            return saveData;
        }
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (string.IsNullOrEmpty(AccountDatabase.CurrentUsername))
            LoadGame();
        else
            LoadAccountGame();

        Debug.Log("Save Location: " + SavePath);
    }

    private void Start()
    {
        StartCoroutine(RestorePlayerStateWhenReady());
        StartCoroutine(PeriodicAutosave());
    }

    private IEnumerator PeriodicAutosave()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(15f, autosaveIntervalSeconds));
            if (PlayerController.Instance != null)
                SaveGame(false);
        }
    }

    private IEnumerator RestorePlayerStateWhenReady()
    {
        // Let PlayerHealth, PlayerCurrency, and progression managers run Start first.
        yield return null;

        for (int frame = 0; frame < 300; frame++)
        {
            PlayerController player = PlayerController.Instance;
            if (player != null)
            {
                RestorePlayerState(player.gameObject);

                string sceneName = SceneManager.GetActiveScene().name;
                if (IsGameplayScene(sceneName) &&
                    saveData.areaProgress != null &&
                    string.IsNullOrWhiteSpace(saveData.areaProgress.lastVisitedArea))
                {
                    saveData.areaProgress.lastVisitedArea = sceneName;
                    SaveGame();
                }

                yield break;
            }

            yield return null;
        }
    }

    private static bool IsGameplayScene(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) &&
               sceneName != "Login" && sceneName != "MainMenu";
    }

    public void SaveGame(bool syncCloud = true)
    {
        EnsureData();
        CapturePlayerState();

        try
        {
            saveData.lastSaveTime =
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string json = JsonUtility.ToJson(saveData, true);
            string directory = Path.GetDirectoryName(SavePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            File.WriteAllText(SavePath, json);

            if (syncCloud && AccountDatabase.IsUnityAccount)
                _ = UnityCloudSaveSync.SaveAsync(json);

            Debug.Log("Game Saved Successfully!");
        }
        catch (Exception exception)
        {
            Debug.LogError("Save Failed: " + exception.Message);
        }
    }

    private void EnsureData()
    {
        if (saveData == null)
            saveData = new SaveData();

        if (saveData.storyProgress == null)
            saveData.storyProgress = new StoryProgress();
        if (saveData.storyProgress.completedDialogueIDs == null)
            saveData.storyProgress.completedDialogueIDs = new string[0];
        if (saveData.questProgress == null)
            saveData.questProgress = new QuestSaveData();
        if (saveData.questProgress.activeQuests == null)
            saveData.questProgress.activeQuests = new System.Collections.Generic.List<QuestSaveEntry>();
        if (saveData.questProgress.completedQuestIDs == null)
            saveData.questProgress.completedQuestIDs = new System.Collections.Generic.List<string>();
        if (saveData.areaProgress == null)
            saveData.areaProgress = new AreaProgressData();
        if (saveData.endlessTrialProgress == null)
        {
            saveData.endlessTrialProgress =
                new EndlessTrialProgress();
        }
        if (saveData.areaProgress.unlockedAreas == null)
            saveData.areaProgress.unlockedAreas = new System.Collections.Generic.List<string>();
        if (saveData.areaProgress.completedAreas == null)
            saveData.areaProgress.completedAreas = new System.Collections.Generic.List<string>();
        if (saveData.areaProgress.completedBattles == null)
            saveData.areaProgress.completedBattles = new System.Collections.Generic.List<string>();
        if (saveData.inventory == null)
            saveData.inventory = new System.Collections.Generic.List<SavedInventoryStack>();
        if (saveData.equipment == null)
            saveData.equipment = new System.Collections.Generic.List<SavedEquipmentSlot>();
        if (saveData.relics == null)
            saveData.relics = new System.Collections.Generic.List<SavedRelicSlot>();

    }

    private void CapturePlayerState()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null)
            return;

        GameObject playerObject = player.gameObject;
        PlayerHealth health = playerObject.GetComponent<PlayerHealth>();
        PlayerMagic magic = playerObject.GetComponent<PlayerMagic>();
        PlayerCurrency currency = playerObject.GetComponent<PlayerCurrency>();
        InventorySystem inventory = playerObject.GetComponent<InventorySystem>();
        EquipmentManager equipment = playerObject.GetComponent<EquipmentManager>();
        RelicManager relics = playerObject.GetComponent<RelicManager>();

        if (health != null)
            saveData.playerHealth = health.currentHealth;
        if (magic != null)
            saveData.playerMana = magic.CurrentMana;
        if (currency != null)
        {
            saveData.gold = currency.CurrentGold;
            saveData.hasGoldData = true;
        }
        if (inventory != null)
            saveData.inventory = inventory.CaptureItems();
        if (equipment != null)
            saveData.equipment = equipment.CaptureEquipment();
        if (relics != null)
            saveData.relics = relics.CaptureRelics();

        saveData.hasPlayerState = health != null || magic != null ||
                                  inventory != null || equipment != null || relics != null;
    }

    private void RestorePlayerState(GameObject playerObject)
    {
        EnsureData();
        if (!saveData.hasPlayerState || playerObject == null)
            return;

        InventorySystem inventory = playerObject.GetComponent<InventorySystem>();
        EquipmentManager equipment = playerObject.GetComponent<EquipmentManager>();
        RelicManager relics = playerObject.GetComponent<RelicManager>();

        if (inventory != null)
            inventory.RestoreItems(saveData.inventory);
        if (equipment != null)
            equipment.RestoreEquipment(saveData.equipment);
        if (relics != null)
            relics.RestoreRelics(saveData.relics);

        PlayerHealth health = playerObject.GetComponent<PlayerHealth>();
        PlayerMagic magic = playerObject.GetComponent<PlayerMagic>();
        PlayerCurrency currency = playerObject.GetComponent<PlayerCurrency>();
        if (health != null)
            health.ApplySavedHealth(saveData.playerHealth);
        if (magic != null)
            magic.ApplySavedMana(saveData.playerMana);
        if (currency != null && saveData.hasGoldData)
            currency.ApplySavedGold(saveData.gold);
    }

    public void ApplySavedPlayerState()
    {
        PlayerController player = PlayerController.Instance;
        if (player != null)
            RestorePlayerState(player.gameObject);
    }

    public static bool ImportCloudSave(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null)
                return false;

            string directory = Path.GetDirectoryName(CurrentSavePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(CurrentSavePath, json);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError("Cloud save could not be imported: " + exception.Message);
            return false;
        }
    }

    public void SetGold(int amount, bool saveImmediately = true)
    {
        if (saveData == null)
            saveData = new SaveData();

        saveData.gold = Mathf.Max(0, amount);
        saveData.hasGoldData = true;

        if (saveImmediately)
            SaveGame();
    }

    public void LoadGame()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                saveData = new SaveData();

                Debug.Log("No Save Found. New Game Initialized.");
                return;
            }

            string json = File.ReadAllText(SavePath);

            saveData = JsonUtility.FromJson<SaveData>(json);

            if (saveData == null)
                saveData = new SaveData();
            EnsureData();

            Debug.Log("Game Loaded Successfully!");
        }
        catch (Exception exception)
        {
            Debug.LogError("Load Failed: " + exception.Message);
            saveData = new SaveData();
        }
    }

    public void LoadAccountGame()
    {
        if (string.IsNullOrEmpty(AccountDatabase.CurrentUsername))
        {
            LoadGame();
            return;
        }

        string accountSavePath = SavePath;
        if (!File.Exists(accountSavePath))
        {
            // Keep existing single-player progress when the first account is created.
            string legacyPath = Path.Combine(
                Application.persistentDataPath,
                "crown_of_ashes_save.json");
            if (File.Exists(legacyPath))
            {
                try
                {
                    File.Copy(legacyPath, accountSavePath, false);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Legacy save could not be copied: " + exception.Message);
                }
            }
        }

        LoadGame();
    }

    public void UnlockArea(string areaID)
    {
        if (saveData.areaProgress == null)
            saveData.areaProgress = new AreaProgressData();

        if (!saveData.areaProgress.unlockedAreas.Contains(areaID))
        {
            saveData.areaProgress.unlockedAreas.Add(areaID);
            SaveGame();

            Debug.Log("Area Unlocked: " + areaID);
        }
    }

    public void CompleteArea(string areaID)
    {
        if (saveData.areaProgress == null)
            saveData.areaProgress = new AreaProgressData();

        if (!saveData.areaProgress.completedAreas.Contains(areaID))
        {
            saveData.areaProgress.completedAreas.Add(areaID);
            SaveGame();

            Debug.Log("Area Completed: " + areaID);
        }
    }

    public void CompleteBattle(string battleID)
    {
        if (saveData.areaProgress == null)
            saveData.areaProgress = new AreaProgressData();

        if (!saveData.areaProgress.completedBattles.Contains(battleID))
        {
            saveData.areaProgress.completedBattles.Add(battleID);
            SaveGame();

            Debug.Log("Battle Completed: " + battleID);
        }
    }

    public void SetLastVisitedArea(string areaID)
    {
        if (saveData.areaProgress == null)
            saveData.areaProgress = new AreaProgressData();

        saveData.areaProgress.lastVisitedArea = areaID;
        SaveGame();

        Debug.Log("Last Visited Area: " + areaID);
    }

    public bool IsAreaUnlocked(string areaID)
    {
        return saveData.areaProgress != null &&
               saveData.areaProgress.unlockedAreas.Contains(areaID);
    }

    public bool IsAreaCompleted(string areaID)
    {
        return saveData.areaProgress != null &&
               saveData.areaProgress.completedAreas.Contains(areaID);
    }

    public bool IsBattleCompleted(string battleID)
    {
        return saveData.areaProgress != null &&
               saveData.areaProgress.completedBattles.Contains(battleID);
    }

    public void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
        }

        saveData = new SaveData();

        Debug.Log("Save Data Deleted.");
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
