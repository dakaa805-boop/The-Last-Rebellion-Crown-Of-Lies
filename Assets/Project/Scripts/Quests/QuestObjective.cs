
using System;
using UnityEngine;

public enum QuestObjectiveType
{
    TalkToNPC,
    KillEnemy,
    CollectItem,
    ReachLocation
}

[Serializable]
public class QuestObjective
{
    [Header("Objective Information")]
    public string objectiveID;

    [TextArea(2, 4)]
    public string description;

    [Header("Objective Settings")]
    public QuestObjectiveType objectiveType;

    public string targetID;

    [Min(1)]
    public int requiredAmount = 1;
}
