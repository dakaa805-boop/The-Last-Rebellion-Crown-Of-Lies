
using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    [Header("Save Information")]
    public string saveVersion = "1.0";
    public string lastSaveTime;

    [Header("Story Progress")]
    public StoryProgress storyProgress;

    public SaveData()
    {
        storyProgress = new StoryProgress();
    }
}
