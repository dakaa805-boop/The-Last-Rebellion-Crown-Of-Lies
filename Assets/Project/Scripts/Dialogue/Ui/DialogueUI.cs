
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button continueButton;

    private DialogueManager dialogueManager;

    private void Awake()
    {
        dialogueManager = DialogueManager.Instance;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (dialogueManager == null)
        {
            dialogueManager = DialogueManager.Instance;
        }

        if (dialogueManager == null)
            return;

        dialogueManager.OnDialogueStarted += HandleDialogueStarted;
        dialogueManager.OnDialogueLineChanged += HandleDialogueLineChanged;
        dialogueManager.OnDialogueEnded += HandleDialogueEnded;
    }

    private void OnDisable()
    {
        if (dialogueManager == null)
            return;

        dialogueManager.OnDialogueStarted -= HandleDialogueStarted;
        dialogueManager.OnDialogueLineChanged -= HandleDialogueLineChanged;
        dialogueManager.OnDialogueEnded -= HandleDialogueEnded;
    }

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(HandleContinueClicked);
        }
    }

    private void OnDestroy()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(HandleContinueClicked);
        }
    }

    private void HandleDialogueStarted(DialogueData dialogue)
    {
        dialoguePanel.SetActive(true);
    }

    private void HandleDialogueLineChanged(DialogueLine line)
    {
        speakerNameText.text = line.speakerName;
        dialogueText.text = line.dialogueText;
    }

    private void HandleDialogueEnded(DialogueData dialogue)
    {
        dialoguePanel.SetActive(false);
    }

    private void HandleContinueClicked()
    {
        if (dialogueManager != null)
        {
            dialogueManager.NextLine();
        }
    }
}
