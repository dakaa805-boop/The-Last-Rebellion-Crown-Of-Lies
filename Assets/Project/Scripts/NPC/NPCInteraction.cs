
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("NPC Dialogue")]
    [SerializeField] private DialogueData dialogueData;

    [Header("Interaction Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactionPrompt;

    private bool playerInRange;
    private DialogueManager dialogueManager;

    private void Start()
    {
        dialogueManager = DialogueManager.Instance;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (dialogueManager != null)
            dialogueManager.OnDialogueEnded += HandleDialogueEnded;
        else
            Debug.LogError("DialogueManager not found!");
    }

    private void OnDestroy()
    {
        if (dialogueManager != null)
            dialogueManager.OnDialogueEnded -= HandleDialogueEnded;
    }

    private void Update()
    {
        if (!playerInRange)
            return;

        if (dialogueManager == null)
            return;

        if (dialogueManager.IsDialogueActive)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            if (dialogueData == null)
            {
                Debug.LogError("NPC Dialogue Data is missing!");
                return;
            }

            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            dialogueManager.StartDialogue(dialogueData);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInRange = true;

        if (interactionPrompt != null &&
            !dialogueManager.IsDialogueActive)
        {
            interactionPrompt.SetActive(true);
        }

        Debug.Log("Player is near NPC: " + gameObject.name);
        Debug.Log("Press E to interact.");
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
        if (playerInRange && interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }
}
