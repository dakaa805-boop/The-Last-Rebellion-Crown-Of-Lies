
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

        if (saveData.storyProgress.completedDialogueIDs == null)
        {
            saveData.storyProgress.completedDialogueIDs =
                new string[0];
        }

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
