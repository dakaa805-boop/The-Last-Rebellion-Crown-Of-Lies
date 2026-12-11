
using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private SaveData saveData;

    private string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            "crown_of_ashes_save.json"
        );

    public SaveData Data => saveData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadGame();

        Debug.Log("Save Location: " + SavePath);
    }

    public void SaveGame()
    {
        if (saveData == null)
            saveData = new SaveData();

        if (saveData.storyProgress == null)
            saveData.storyProgress = new StoryProgress();

        if (saveData.storyProgress.completedDialogueIDs == null)
        {
            saveData.storyProgress.completedDialogueIDs =
                new string[0];
        }

        if (saveData.questProgress == null)
            saveData.questProgress = new QuestSaveData();

        try
        {
            saveData.lastSaveTime =
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string json = JsonUtility.ToJson(saveData, true);

            File.WriteAllText(SavePath, json);

            Debug.Log("Game Saved Successfully!");
        }
        catch (Exception exception)
        {
            Debug.LogError("Save Failed: " + exception.Message);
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

            if (saveData.storyProgress == null)
                saveData.storyProgress = new StoryProgress();

            if (saveData.questProgress == null)
                saveData.questProgress = new QuestSaveData();

            if (saveData.questProgress.activeQuests == null)
                saveData.questProgress.activeQuests =
                    new System.Collections.Generic.List<QuestSaveEntry>();

            if (saveData.questProgress.completedQuestIDs == null)
                saveData.questProgress.completedQuestIDs =
                    new System.Collections.Generic.List<string>();

            Debug.Log("Game Loaded Successfully!");
        }
        catch (Exception exception)
        {
            Debug.LogError("Load Failed: " + exception.Message);
            saveData = new SaveData();
        }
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
}
