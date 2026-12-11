
using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Quest Runtime Data")]
    [SerializeField] private List<QuestData> activeQuests =
        new List<QuestData>();

    [SerializeField] private List<QuestData> completedQuests =
        new List<QuestData>();

    public event Action<QuestData> OnQuestAccepted;
    public event Action<QuestData> OnQuestCompleted;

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
        DontDestroyOnLoad(gameObject);

        Debug.Log("QuestManager initialized!");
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
            Debug.LogError("Cannot accept quest: QuestData is null!");
            return false;
        }

        if (string.IsNullOrWhiteSpace(quest.questID))
        {
            Debug.LogError("Cannot accept quest: Quest ID is empty!");
            return false;
        }

        if (IsQuestActive(quest.questID))
        {
            Debug.LogWarning(
                "Quest is already active: " + quest.questID
            );
            return false;
        }

        if (IsQuestCompleted(quest.questID))
        {
            Debug.LogWarning(
                "Quest has already been completed: " + quest.questID
            );
            return false;
        }

        activeQuests.Add(quest);

        Debug.Log("Quest Accepted: " + quest.questTitle);

        OnQuestAccepted?.Invoke(quest);

        return true;
    }

    public bool CompleteQuest(string questID)
    {
        QuestData quest = GetActiveQuest(questID);

        if (quest == null)
        {
            Debug.LogWarning(
                "Cannot complete quest. Active quest not found: " + questID
            );
            return false;
        }

        activeQuests.Remove(quest);
        completedQuests.Add(quest);

        Debug.Log("Quest Completed: " + quest.questTitle);

        OnQuestCompleted?.Invoke(quest);

        return true;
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
}
