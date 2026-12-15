
using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Quest Database")]
    [SerializeField]
    private List<QuestData> allQuests =
        new List<QuestData>();

    [Header("Quest Runtime Data")]
    [SerializeField]
    private List<QuestData> activeQuests =
        new List<QuestData>();

    [SerializeField]
    private List<QuestData> completedQuests =
        new List<QuestData>();

    private Dictionary<string, List<QuestObjectiveProgress>>
        objectiveProgress =
        new Dictionary<string, List<QuestObjectiveProgress>>();

    public event Action<QuestData> OnQuestAccepted;
    public event Action<QuestData> OnQuestCompleted;

    public event Action<QuestData, int, int, int>
        OnObjectiveProgressChanged;

    public IReadOnlyList<QuestData> ActiveQuests => activeQuests;
    public IReadOnlyList<QuestData> CompletedQuests => completedQuests;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Debug.Log("QuestManager initialized!");
    }

    private void Start()
    {
        LoadQuestProgress();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool AcceptQuest(QuestData quest)
    {
        if (quest == null)
        {
            Debug.LogError("QuestData is null!");
            return false;
        }

        if (string.IsNullOrWhiteSpace(quest.questID))
        {
            Debug.LogError("Quest ID is empty!");
            return false;
        }

        if (IsQuestActive(quest.questID) ||
            IsQuestCompleted(quest.questID))
        {
            Debug.LogWarning(
                "Quest already accepted or completed: " +
                quest.questID
            );
            return false;
        }

        if (quest.objectives == null ||
            quest.objectives.Count == 0)
        {
            Debug.LogError(
                "Quest has no objectives: " + quest.questID
            );
            return false;
        }

        activeQuests.Add(quest);

        CreateObjectiveProgress(quest);

        Debug.Log("Quest Accepted: " + quest.questTitle);

        SaveQuestProgress();

        OnQuestAccepted?.Invoke(quest);

        return true;
    }

    public bool AcceptQuestByID(string questID)
    {
        QuestData quest = FindQuestData(questID);
        if (quest == null)
        {
            Debug.LogError("Quest asset not found: " + questID);
            return false;
        }

        return AcceptQuest(quest);
    }

    private void CreateObjectiveProgress(QuestData quest)
    {
        List<QuestObjectiveProgress> progressList =
            new List<QuestObjectiveProgress>();

        foreach (QuestObjective objective in quest.objectives)
        {
            int required = objective != null
                ? objective.requiredAmount
                : 1;

            progressList.Add(
                new QuestObjectiveProgress(required)
            );
        }

        objectiveProgress[quest.questID] = progressList;
    }

    public bool AddObjectiveProgress(
        string targetID,
        QuestObjectiveType objectiveType,
        int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(targetID) || amount <= 0)
            return false;

        bool progressUpdated = false;

        foreach (QuestData quest in activeQuests)
        {
            if (quest == null || quest.objectives == null)
                continue;

            if (!objectiveProgress.TryGetValue(
                quest.questID, out var progressList))
                continue;

            for (int i = 0; i < quest.objectives.Count; i++)
            {
                QuestObjective objective = quest.objectives[i];

                if (objective == null)
                    continue;

                if (objective.objectiveType != objectiveType ||
                    objective.targetID != targetID)
                    continue;

                QuestObjectiveProgress progress = progressList[i];

                if (progress.IsCompleted)
                    continue;

                progress.AddProgress(amount);

                progressUpdated = true;

                Debug.Log(
                    "Quest Progress: " +
                    quest.questTitle +
                    " | " + objective.description +
                    " | " + progress.currentAmount +
                    "/" + progress.requiredAmount
                );

                OnObjectiveProgressChanged?.Invoke(
                    quest,
                    i,
                    progress.currentAmount,
                    progress.requiredAmount
                );
            }
        }

        if (progressUpdated)
        {
            List<QuestData> questsToComplete =
                new List<QuestData>();

            foreach (QuestData quest in activeQuests)
            {
                if (AreAllObjectivesCompleted(quest))
                    questsToComplete.Add(quest);
            }

            foreach (QuestData quest in questsToComplete)
            {
                CompleteQuest(quest.questID);
            }

            // Simpan progress yang belum menyelesaikan quest.
            SaveQuestProgress();
        }

        return progressUpdated;
    }

    public bool AreAllObjectivesCompleted(QuestData quest)
    {
        if (quest == null ||
            quest.objectives == null ||
            quest.objectives.Count == 0)
            return false;

        if (!objectiveProgress.TryGetValue(
            quest.questID, out var progressList))
            return false;

        if (progressList.Count != quest.objectives.Count)
            return false;

        foreach (QuestObjectiveProgress progress in progressList)
        {
            if (progress == null || !progress.IsCompleted)
                return false;
        }

        return true;
    }

    public QuestObjectiveProgress GetObjectiveProgress(
        string questID,
        int objectiveIndex)
    {
        if (!objectiveProgress.TryGetValue(
            questID, out var progressList))
            return null;

        if (objectiveIndex < 0 ||
            objectiveIndex >= progressList.Count)
            return null;

        return progressList[objectiveIndex];
    }

    public bool CompleteQuest(string questID)
    {
        QuestData quest = GetActiveQuest(questID);

        if (quest == null)
        {
            Debug.LogWarning(
                "Active quest not found: " + questID
            );
            return false;
        }

        if (!AreAllObjectivesCompleted(quest))
        {
            Debug.LogWarning(
                "Quest objectives are not completed: " + questID
            );
            return false;
        }

        PlayerCurrency currency = null;

        if (quest.rewardGold > 0)
        {
            currency = FindAnyObjectByType<PlayerCurrency>();

            if (currency == null)
            {
                Debug.LogError(
                    "Quest reward failed: PlayerCurrency not found!"
                );
                return false;
            }
        }

        // Ubah status quest terlebih dahulu.
        activeQuests.Remove(quest);
        completedQuests.Add(quest);

        // Tambahkan Gold tanpa menyimpan lebih dahulu.
        if (currency != null)
        {
            currency.AddGold(quest.rewardGold, false);

            Debug.Log(
                "Quest Reward Received: +" +
                quest.rewardGold + " Gold"
            );
        }

        // Simpan status quest dan Gold dalam satu save.
        SaveQuestProgress();

        Debug.Log("Quest Completed: " + quest.questTitle);

        OnQuestCompleted?.Invoke(quest);

        return true;
    }

    private void SaveQuestProgress()
    {
        if (SaveManager.Instance == null ||
            SaveManager.Instance.Data == null)
        {
            Debug.LogWarning(
                "Cannot save quest progress: SaveManager unavailable."
            );
            return;
        }

        QuestSaveData saveData = new QuestSaveData();

        foreach (QuestData quest in activeQuests)
        {
            if (quest == null)
                continue;

            QuestSaveEntry entry = new QuestSaveEntry
            {
                questID = quest.questID
            };

            if (objectiveProgress.TryGetValue(
                quest.questID, out var progressList))
            {
                foreach (QuestObjectiveProgress progress in progressList)
                {
                    entry.objectiveAmounts.Add(
                        progress.currentAmount
                    );
                }
            }

            saveData.activeQuests.Add(entry);
        }

        foreach (QuestData quest in completedQuests)
        {
            if (quest != null &&
                !saveData.completedQuestIDs.Contains(quest.questID))
            {
                saveData.completedQuestIDs.Add(quest.questID);
            }
        }

        SaveManager.Instance.Data.questProgress = saveData;
        SaveManager.Instance.SaveGame();
    }

    private void LoadQuestProgress()
    {
        if (SaveManager.Instance == null ||
            SaveManager.Instance.Data == null)
        {
            Debug.LogWarning(
                "Quest loading skipped: SaveManager unavailable."
            );
            return;
        }

        QuestSaveData savedData =
            SaveManager.Instance.Data.questProgress;

        if (savedData == null)
            return;

        activeQuests.Clear();
        completedQuests.Clear();
        objectiveProgress.Clear();

        // Pulihkan quest aktif dan objective progress.
        foreach (QuestSaveEntry entry in savedData.activeQuests)
        {
            if (entry == null)
                continue;

            QuestData quest = FindQuestData(entry.questID);

            if (quest == null)
            {
                Debug.LogWarning(
                    "Quest asset not found: " + entry.questID
                );
                continue;
            }

            if (quest.objectives == null ||
                quest.objectives.Count == 0)
                continue;

            activeQuests.Add(quest);
            CreateObjectiveProgress(quest);

            List<QuestObjectiveProgress> progressList =
                objectiveProgress[quest.questID];

            int count = Mathf.Min(
                progressList.Count,
                entry.objectiveAmounts.Count
            );

            for (int i = 0; i < count; i++)
            {
                progressList[i].AddProgress(
                    entry.objectiveAmounts[i]
                );
            }

            Debug.Log(
                "Active Quest Restored: " + quest.questTitle
            );
        }

        // Pulihkan quest yang sudah selesai.
        foreach (string questID in savedData.completedQuestIDs)
        {
            QuestData quest = FindQuestData(questID);

            if (quest == null)
            {
                Debug.LogWarning(
                    "Completed quest asset not found: " + questID
                );
                continue;
            }

            if (!IsQuestCompleted(questID))
                completedQuests.Add(quest);
        }

        Debug.Log(
            "Quest Load Complete | Active: " +
            activeQuests.Count +
            " | Completed: " +
            completedQuests.Count
        );
    }

    public void ResetForNewGame()
    {
        activeQuests.Clear();
        completedQuests.Clear();
        objectiveProgress.Clear();
        SaveQuestProgress();
    }

    private QuestData FindQuestData(string questID)
    {
        return allQuests.Find(
            quest => quest != null && quest.questID == questID
        );
    }

    public bool IsQuestActive(string questID)
    {
        return GetActiveQuest(questID) != null;
    }

    public bool IsQuestCompleted(string questID)
    {
        if (string.IsNullOrWhiteSpace(questID))
            return false;

        return completedQuests.Exists(
            quest => quest != null && quest.questID == questID
        );
    }

    public QuestData GetActiveQuest(string questID)
    {
        if (string.IsNullOrWhiteSpace(questID))
            return null;

        return activeQuests.Find(
            quest => quest != null && quest.questID == questID
        );
    }

    [ContextMenu("Testing/Reset QUEST_001 Progress")]
    public void ResetQuest001ForTesting()
    {
        const string questID = "QUEST_001";

        activeQuests.RemoveAll(
            quest => quest != null && quest.questID == questID
        );

        completedQuests.RemoveAll(
            quest => quest != null && quest.questID == questID
        );

        objectiveProgress.Remove(questID);

        SaveQuestProgress();

        Debug.Log(
            "QUEST_001 reset successfully. Ready for testing!"
        );
    }
}
