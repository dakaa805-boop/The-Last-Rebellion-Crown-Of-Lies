
using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Transform questContent;
    [SerializeField] private TMP_Text questTextPrefab;

    private QuestManager questManager;

    private void Start()
    {
        questManager = QuestManager.Instance;

        if (questManager == null)
        {
            Debug.LogError("QuestManager not found!");
            return;
        }

        questManager.OnQuestAccepted += HandleQuestChanged;
        questManager.OnQuestCompleted += HandleQuestChanged;
        questManager.OnObjectiveProgressChanged += HandleObjectiveChanged;

        RefreshQuestUI();
    }

    private void OnDestroy()
    {
        if (questManager == null)
            return;

        questManager.OnQuestAccepted -= HandleQuestChanged;
        questManager.OnQuestCompleted -= HandleQuestChanged;
        questManager.OnObjectiveProgressChanged -= HandleObjectiveChanged;
    }

    private void HandleQuestChanged(QuestData quest)
    {
        RefreshQuestUI();
    }

    private void HandleObjectiveChanged(
        QuestData quest,
        int objectiveIndex,
        int currentAmount,
        int requiredAmount)
    {
        RefreshQuestUI();
    }

    public void RefreshQuestUI()
    {
        if (questContent == null || questTextPrefab == null)
        {
            Debug.LogError("Quest UI references are missing!");
            return;
        }

        // Hapus tampilan sebelumnya.
        foreach (Transform child in questContent)
        {
            Destroy(child.gameObject);
        }

        if (questManager == null ||
            questManager.ActiveQuests.Count == 0)
        {
            CreateText("NO ACTIVE QUEST", 22, true);
            return;
        }

        foreach (QuestData quest in questManager.ActiveQuests)
        {
            if (quest == null)
                continue;

            CreateText(quest.questTitle, 24, true);

            CreateText(
                quest.questDescription,
                16,
                false
            );

            CreateText("OBJECTIVES", 18, true);

            for (int i = 0; i < quest.objectives.Count; i++)
            {
                QuestObjective objective = quest.objectives[i];

                if (objective == null)
                    continue;

                QuestObjectiveProgress progress =
                    questManager.GetObjectiveProgress(
                        quest.questID,
                        i
                    );

                if (progress == null)
                    continue;

                string status = progress.IsCompleted ? "[DONE]" : "[ ]";

                string objectiveText =
                    status + " " +
                    objective.description +
                    " (" +
                    progress.currentAmount +
                    "/" +
                    progress.requiredAmount +
                    ")";

                CreateText(objectiveText, 16, false);
            }

            CreateText("", 8, false);
        }
    }

    private void CreateText(
        string content,
        float fontSize,
        bool bold)
    {
        TMP_Text newText = Instantiate(
            questTextPrefab,
            questContent
        );

        newText.text = bold
            ? "<b>" + content + "</b>"
            : content;

        newText.fontSize = fontSize;
        newText.textWrappingMode = TextWrappingModes.Normal;
    }
}
