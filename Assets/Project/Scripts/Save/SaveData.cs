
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

    [Header("Quest Progress")]
    public QuestSaveData questProgress;

    [Header("Area Progress")]
    public AreaProgressData areaProgress;

    [Header("Player Currency")]
    public int gold;
    public bool hasGoldData;

    public SaveData()
    {
        storyProgress = new StoryProgress();
        questProgress = new QuestSaveData();
        areaProgress = new AreaProgressData();
    
    }
}
