
using System;
using System.Collections.Generic;

[Serializable]
public class QuestSaveData
{
    public List<QuestSaveEntry> activeQuests =
        new List<QuestSaveEntry>();

    public List<string> completedQuestIDs =
        new List<string>();
}

[Serializable]
public class QuestSaveEntry
{
    public string questID;

    public List<int> objectiveAmounts =
        new List<int>();
}
