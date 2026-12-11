
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Dialogue")]
    [SerializeField] private DialogueData dialogueData;
    [SerializeField] private DialogueData repeatDialogueData;

    [Header("Story Reference")]
    [SerializeField] private StoryManager storyManager;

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
        {
            StartNPCDialogue();
        }
    }

    private void StartNPCDialogue()
    {
        bool firstDialogueCompleted =
            storyManager.IsDialogueCompleted(dialogueData.dialogueID);

        bool followUpCompleted =
            repeatDialogueData != null &&
            storyManager.IsDialogueCompleted(repeatDialogueData.dialogueID);

        // Semua dialog sudah selesai.
        if (firstDialogueCompleted && followUpCompleted)
        {
            Debug.Log("Liem: All dialogues completed. NPC is idle.");
            return;
        }

        DialogueData selectedDialogue;

        // Pertemuan pertama.
        if (!firstDialogueCompleted)
        {
            selectedDialogue = dialogueData;
        }
        // Dialog lanjutan.
        else
        {
            selectedDialogue = repeatDialogueData;
        }

        if (selectedDialogue == null)
        {
            Debug.LogError("Selected Dialogue Data is missing!");
            return;
        }

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        dialogueManager.StartDialogue(selectedDialogue);
    }

    private void RefreshInteractionPrompt()
    {
        if (interactionPrompt == null)
            return;

        bool canShowPrompt =
            playerInRange &&
            !dialogueManager.IsDialogueActive &&
            !AreAllDialoguesCompleted();

        interactionPrompt.SetActive(canShowPrompt);
    }

    private bool AreAllDialoguesCompleted()
    {
        if (dialogueData == null || repeatDialogueData == null)
            return false;

        bool firstCompleted =
            storyManager.IsDialogueCompleted(dialogueData.dialogueID);

        bool followUpCompleted =
            storyManager.IsDialogueCompleted(repeatDialogueData.dialogueID);

        return firstCompleted && followUpCompleted;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInRange = true;

        Debug.Log("Player is near NPC: " + gameObject.name);
        Debug.Log("Press ENTER to interact.");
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
        Debug.Log("NPC dialogue ended: " + dialogue.dialogueID);

        RefreshInteractionPrompt();
    }
}
