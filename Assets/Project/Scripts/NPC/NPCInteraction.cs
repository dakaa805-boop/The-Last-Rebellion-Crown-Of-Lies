
using System.Collections.Generic;
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Dialogues")]
    [SerializeField]
    private List<DialogueData> dialogues =
        new List<DialogueData>();

    [Header("Story Reference")]
    [SerializeField] private StoryManager storyManager;

    [Header("Quest Reference")]
    [SerializeField] private string questTargetID = "NPC_LIEM";

    [Header("Interaction Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactionKey = KeyCode.Return;

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactionPrompt;

    [Header("Endless Trial Guardian")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private bool isEndlessTrialGuardian = false;
    [SerializeField] private int requiredWave = 10;
    [SerializeField] private DialogueData notQualifiedDialogue;
    [SerializeField] private DialogueData qualifiedDialogue;
    [SerializeField] private GameObject nextStageAccess;

    private bool playerInRange;
    private DialogueManager dialogueManager;

    private void Start()
    {
        dialogueManager = DialogueManager.Instance;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager not found!");
            return;
        }

        if (storyManager == null)
        {
            Debug.LogError("StoryManager is not assigned!");
            return;
        }

        dialogueManager.OnDialogueEnded += HandleDialogueEnded;

        if (isEndlessTrialGuardian)
            RefreshQualificationAccess();

        Debug.Log("NPCInteraction initialized: " + gameObject.name);
    }

    private void OnDestroy()
    {
        if (dialogueManager != null)
            dialogueManager.OnDialogueEnded -= HandleDialogueEnded;
    }

    private void Update()
    {
        if (dialogueManager == null || storyManager == null)
            return;

        RefreshInteractionPrompt();

        if (!playerInRange || dialogueManager.IsDialogueActive)
            return;

        if (Input.GetKeyDown(interactionKey))
            StartNPCDialogue();
    }

    private void StartNPCDialogue()
    {
        if (isEndlessTrialGuardian)
        {
            CheckGuardianQualification();
            return;
        }

        if (dialogues == null || dialogues.Count == 0)
        {
            Debug.LogWarning("NPC has no dialogues assigned!");
            return;
        }

        foreach (DialogueData dialogue in dialogues)
        {
            if (dialogue == null)
                continue;

            if (!storyManager.IsDialogueCompleted(dialogue.dialogueID))
            {
                interactionPrompt?.SetActive(false);
                dialogueManager.StartDialogue(dialogue);
                return;
            }
        }

        Debug.Log("NPC: All dialogues completed.");
    }

    private void CheckGuardianQualification()
    {
        if (SaveManager.Instance == null ||
            SaveManager.Instance.Data == null ||
            SaveManager.Instance.Data.endlessTrialProgress == null)
        {
            Debug.LogError("Endless Trial progress not found!");
            return;
        }

        int highestWave =
            SaveManager.Instance.Data.endlessTrialProgress.highestWave;

        Debug.Log("Guardian Check - Highest Wave: " + highestWave);

        if (highestWave >= requiredWave)
        {
            SaveManager.Instance.Data.endlessTrialProgress
                .qualificationCompleted = true;

            SaveManager.Instance.SaveGame();

            RefreshQualificationAccess();

            if (qualifiedDialogue != null)
                dialogueManager.StartDialogue(qualifiedDialogue);
            else
                Debug.LogWarning("Qualified dialogue is not assigned!");
        }
        else
        {
            if (notQualifiedDialogue != null)
                dialogueManager.StartDialogue(notQualifiedDialogue);
            else
                Debug.LogWarning("Not qualified dialogue is not assigned!");
        }

        interactionPrompt?.SetActive(false);
    }

    private void RefreshQualificationAccess()
    {
        if (!isEndlessTrialGuardian || nextStageAccess == null)
            return;

        bool qualified = false;

        if (SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.endlessTrialProgress != null)
        {
            qualified = SaveManager.Instance.Data.endlessTrialProgress
                .qualificationCompleted;
        }

        nextStageAccess.SetActive(qualified);
    }

    private bool HasPendingDialogue()
    {
        if (isEndlessTrialGuardian)
            return notQualifiedDialogue != null ||
                   qualifiedDialogue != null;

        if (dialogues == null)
            return false;

        foreach (DialogueData dialogue in dialogues)
        {
            if (dialogue != null &&
                !storyManager.IsDialogueCompleted(dialogue.dialogueID))
                return true;
        }

        return false;
    }

    private void RefreshInteractionPrompt()
    {
        if (interactionPrompt == null ||
            dialogueManager == null ||
            storyManager == null)
            return;

        bool canShowPrompt =
            playerInRange &&
            !dialogueManager.IsDialogueActive &&
            HasPendingDialogue();

        interactionPrompt.SetActive(canShowPrompt);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInRange = false;
        interactionPrompt?.SetActive(false);
    }

    private void HandleDialogueEnded(DialogueData dialogue)
    {
        if (dialogue == null)
            return;

        // Mulai wave setelah dialog ujian Guardian selesai.
        if (isEndlessTrialGuardian &&
            dialogue == notQualifiedDialogue)
        {
            if (waveManager != null)
            {
                if (!waveManager.EncounterStarted)
                {
                    Debug.Log("Guardian dialogue selesai. Memulai Wave!");
                    waveManager.BeginEncounter();
                }
            }
            else
            {
                Debug.LogError("WaveManager belum di-assign pada NPC Guardian!");
            }
        }

        bool belongsToThisNPC =
            (dialogues != null && dialogues.Contains(dialogue)) ||
            (isEndlessTrialGuardian &&
             (dialogue == notQualifiedDialogue ||
              dialogue == qualifiedDialogue));

        if (!belongsToThisNPC)
            return;

        if (QuestManager.Instance != null &&
            !string.IsNullOrEmpty(questTargetID))
        {
            QuestManager.Instance.AddObjectiveProgress(
                questTargetID,
                QuestObjectiveType.TalkToNPC,
                1
            );
        }

        RefreshInteractionPrompt();
    }
}
