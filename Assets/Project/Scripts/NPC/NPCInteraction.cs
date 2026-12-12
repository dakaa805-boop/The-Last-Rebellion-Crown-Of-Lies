
using System.Collections.Generic;
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Dialogues")]
    [SerializeField] private List<DialogueData> dialogues =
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

        Debug.Log(
            "NPCInteraction initialized: " + gameObject.name +
            " | Dialogue Count: " + dialogues.Count
        );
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
        if (dialogues == null || dialogues.Count == 0)
        {
            Debug.LogWarning("NPC has no dialogues assigned!");
            return;
        }

        // Cari dialog pertama yang belum selesai.
        foreach (DialogueData dialogue in dialogues)
        {
            if (dialogue == null)
                continue;

            if (!storyManager.IsDialogueCompleted(dialogue.dialogueID))
            {
                if (interactionPrompt != null)
                    interactionPrompt.SetActive(false);

                Debug.Log(
                    "Starting NPC Dialogue: " + dialogue.dialogueID
                );

                dialogueManager.StartDialogue(dialogue);
                return;
            }
        }

        Debug.Log("NPC: All dialogues completed.");
        RefreshInteractionPrompt();
    }

    private bool HasPendingDialogue()
    {
        if (dialogues == null || dialogues.Count == 0)
            return false;

        foreach (DialogueData dialogue in dialogues)
        {
            if (dialogue == null)
                continue;

            if (!storyManager.IsDialogueCompleted(dialogue.dialogueID))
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

        Debug.Log("Player is near NPC: " + gameObject.name);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInRange = false;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        Debug.Log("Player left NPC interaction range.");
    }

    private void HandleDialogueEnded(DialogueData dialogue)
    {
        if (dialogue == null)
            return;

        // Pastikan dialog berasal dari NPC ini.
        if (dialogues == null || !dialogues.Contains(dialogue))
            return;

        Debug.Log("NPC dialogue ended: " + dialogue.dialogueID);

        // Update Quest Objective.
        if (QuestManager.Instance != null)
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
