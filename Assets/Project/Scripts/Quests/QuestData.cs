
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewQuest",
    menuName = "Crown of Ashes/Quest Data"
)]
public class QuestData : ScriptableObject
{
    [Header("Quest Information")]
    public string questID;
    public string questTitle;

    [TextArea(3, 6)]
    public string questDescription;

    public bool isMainQuest = true;

    [Header("Quest Objectives")]
    public List<QuestObjective> objectives =
        new List<QuestObjective>();

    [Header("Quest Rewards")]
    [Min(0)]
    public int rewardGold;
}
