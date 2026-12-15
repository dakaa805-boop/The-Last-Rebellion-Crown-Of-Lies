
using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Transform questContent;
    [SerializeField] private TMP_Text questTextPrefab;

    [Header("Quest UI Controls")]
    [SerializeField] private KeyCode toggleQuestKey = KeyCode.Q;

    private QuestManager questManager;

    private Color goldColor;
    private Color descriptionColor;
    private Color normalColor;
    private Color completedColor;
    public static QuestUI Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ColorUtility.TryParseHtmlString("#D6AD55", out goldColor);
        ColorUtility.TryParseHtmlString("#C8C8C8", out descriptionColor);
        ColorUtility.TryParseHtmlString("#E8E3D7", out normalColor);
        ColorUtility.TryParseHtmlString("#78C98A", out completedColor);

        Debug.Log("QuestUIManager initialized!");
    }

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
        questPanel.SetActive(false);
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
        if (questPanel == null || questContent == null ||
            questTextPrefab == null)
        {
            Debug.LogError("Quest UI references are missing!");
            return;
        }

        foreach (Transform child in questContent)
        {
            Destroy(child.gameObject);
        }

        if (questManager == null ||
            questManager.ActiveQuests.Count == 0)
        {
            CreateText("TIDAK ADA QUEST AKTIF", 20, true, goldColor);
            return;
        }

        foreach (QuestData quest in questManager.ActiveQuests)
        {
            if (quest == null)
                continue;

            CreateText(quest.questTitle, 24, true, goldColor);

            CreateText(
                quest.questDescription,
                15,
                false,
                descriptionColor
            );

            CreateText("TUJUAN", 17, true, goldColor);

            if (quest.objectives == null)
                continue;

            for (int i = 0; i < quest.objectives.Count; i++)
            {
                QuestObjective objective = quest.objectives[i];

                if (objective == null)
                    continue;

                QuestObjectiveProgress progress =
                    questManager.GetObjectiveProgress(
                        quest.questID, i
                    );

                if (progress == null)
                    continue;

                bool completed = progress.IsCompleted;

                string status = completed ? "[X]" : "[ ]";

                string objectiveText =
                    status + " " +
                    objective.description +
                    " (" +
                    progress.currentAmount +
                    "/" +
                    progress.requiredAmount +
                    ")";

                CreateText(
                    objectiveText,
                    15,
                    false,
                    completed ? completedColor : normalColor
                );
            }

            CreateText("", 8, false, normalColor);
        }
    }

    private void CreateText(
        string content,
        float fontSize,
        bool bold,
        Color textColor)
    {
        TMP_Text newText = Instantiate(
            questTextPrefab,
            questContent
        );

        newText.text = bold
            ? "<b>" + content + "</b>"
            : content;

        newText.fontSize = fontSize;
        newText.color = textColor;
        newText.textWrappingMode = TextWrappingModes.Normal;
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleQuestKey))
        {
            ToggleQuestPanel();
        }
    }

    public void ToggleQuestPanel()
    {
        if (questPanel == null)
        {
            Debug.LogError("Quest Panel is not assigned!");
            return;
        }

        bool isActive = !questPanel.activeSelf;

        questPanel.SetActive(isActive);

        if (isActive)
        {
            RefreshQuestUI();
        }

        Debug.Log("Quest Panel: " + (isActive ? "Opened" : "Closed"));
    }

    private void OnApplicationQuit()
    {
        if (Instance == this)
            Instance = null;
    }
}
