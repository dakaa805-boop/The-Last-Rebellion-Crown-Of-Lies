
using System;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public event Action<DialogueData> OnDialogueStarted;
    public event Action<DialogueLine> OnDialogueLineChanged;
    public event Action<DialogueData> OnDialogueEnded;

    public DialogueData CurrentDialogue { get; private set; }

    public int CurrentLineIndex { get; private set; }

    public bool IsDialogueActive { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartDialogue(DialogueData dialogue)
    {
        if (dialogue == null)
        {
            Debug.LogError("DialogueManager: Dialogue is null!");
            return;
        }

        if (dialogue.dialogueLines == null ||
            dialogue.dialogueLines.Count == 0)
        {
            Debug.LogWarning("DialogueManager: No dialogue lines found!");
            return;
        }

        if (IsDialogueActive)
        {
            Debug.LogWarning("A dialogue is already active!");
            return;
        }

        CurrentDialogue = dialogue;
        CurrentLineIndex = 0;
        IsDialogueActive = true;

        Debug.Log("Dialogue Started: " + dialogue.dialogueTitle);

        OnDialogueStarted?.Invoke(CurrentDialogue);

        ShowCurrentLine();
    }

    public void NextLine()
    {
        if (!IsDialogueActive)
        {
            Debug.LogWarning("No active dialogue!");
            return;
        }

        CurrentLineIndex++;

        if (CurrentLineIndex >= CurrentDialogue.dialogueLines.Count)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line =
            CurrentDialogue.dialogueLines[CurrentLineIndex];

        if (line == null)
        {
            Debug.LogWarning("Dialogue line is missing!");
            NextLine();
            return;
        }

        Debug.Log(
            line.speakerName + ": " + line.dialogueText
        );

        OnDialogueLineChanged?.Invoke(line);
    }

    public void EndDialogue()
    {
        if (!IsDialogueActive)
            return;

        DialogueData endedDialogue = CurrentDialogue;

        Debug.Log(
            "Dialogue Ended: " + endedDialogue.dialogueTitle
        );

        IsDialogueActive = false;
        CurrentDialogue = null;
        CurrentLineIndex = 0;

        OnDialogueEnded?.Invoke(endedDialogue);
    }
    
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

}
