using System;
using System.Collections.Generic;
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

    [Header("Endless Trial Progress")]
    public EndlessTrialProgress endlessTrialProgress;

    [Header("Player Currency")]
    public int gold;
    public bool hasGoldData;

    [Header("Player State")]
    public bool hasPlayerState;
    public int playerHealth;
    public float playerMana;

    [Header("Inventory and Equipment")]
    public List<SavedInventoryStack> inventory =
        new List<SavedInventoryStack>();

    public List<SavedEquipmentSlot> equipment =
        new List<SavedEquipmentSlot>();

    public List<SavedRelicSlot> relics =
        new List<SavedRelicSlot>();

    public SaveData()
    {
        storyProgress = new StoryProgress();
        questProgress = new QuestSaveData();
        areaProgress = new AreaProgressData();
        endlessTrialProgress = new EndlessTrialProgress();
    }
}

[Serializable]
public class SavedInventoryStack
{
    public string itemID;
    public int quantity;
}

[Serializable]
public class SavedEquipmentSlot
{
    public int slotType;
    public string equipmentID;
}

[Serializable]
public class SavedRelicSlot
{
    public int slotIndex;
    public string itemID;
}