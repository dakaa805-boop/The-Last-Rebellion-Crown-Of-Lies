
using System;
using System.Collections.Generic;
using UnityEngine;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance { get; private set; }

    [Header("Story Configuration")]
    [SerializeField] private StoryData storyData;

    [Header("Story Progress")]
    [SerializeField] private StoryProgress storyProgress;

    public event Action<StoryChapter> OnChapterStarted;
    public event Action<StoryChapter> OnChapterCompleted;

    public StoryChapter CurrentChapter { get; private set; }

    public StoryProgress Progress => storyProgress;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        InitializeStory();

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded +=
                HandleDialogueEnded;
        }
        else
        {
            Debug.LogWarning(
                "StoryManager: DialogueManager not found!"
            );
        }
    }

    private void InitializeStory()
    {
        if (storyData == null)
        {
            Debug.LogError("StoryManager: StoryData is not assigned!");
            return;
        }

        if (storyData.chapters == null ||
            storyData.chapters.Count == 0)
        {
            Debug.LogError("StoryManager: No chapters found!");
            return;
        }

        if (SaveManager.Instance != null &&
            SaveManager.Instance.Data != null)
        {
            storyProgress =
                SaveManager.Instance.Data.storyProgress;
        }

        if (storyProgress == null)
        {
            storyProgress = new StoryProgress();
        }

        if (storyProgress.completedChapterIDs == null)
        {
            storyProgress.completedChapterIDs =
                new string[0];
        }

        // Check whether the entire story is completed.
        if (string.IsNullOrEmpty(storyProgress.currentChapterID)
            && storyData.chapters.TrueForAll(
                chapter => chapter != null &&
                IsChapterCompleted(chapter.chapterID)))
        {
            CurrentChapter = null;

            Debug.Log("Main Story Already Completed!");
            return;
        }

        if (!string.IsNullOrEmpty(storyProgress.currentChapterID))
        {
            CurrentChapter = storyData.chapters.Find(
                chapter => chapter != null &&
                chapter.chapterID == storyProgress.currentChapterID
            );
        }

        if (CurrentChapter == null)
        {
            StartFirstChapter();
        }
        else
        {
            storyProgress.currentChapterIndex =
                storyData.chapters.IndexOf(CurrentChapter);

            Debug.Log(
                "Story Loaded: " + CurrentChapter.chapterName
            );
        }
    }

    private void StartFirstChapter()
    {
        StoryChapter firstChapter = storyData.chapters[0];

        if (firstChapter == null)
        {
            Debug.LogError("First Story Chapter is missing!");
            return;
        }

        StartChapter(firstChapter);
    }

    public void StartChapter(StoryChapter chapter)
    {
        if (chapter == null)
        {
            Debug.LogWarning("Cannot start a null chapter!");
            return;
        }

        if (!storyData.chapters.Contains(chapter))
        {
            Debug.LogWarning(
                "Chapter does not belong to this StoryData!"
            );
            return;
        }

        if (IsChapterCompleted(chapter.chapterID))
        {
            Debug.LogWarning(
                "This chapter has already been completed!"
            );
            return;
        }

        CurrentChapter = chapter;

        storyProgress.currentChapterID = chapter.chapterID;

        storyProgress.currentChapterIndex =
            storyData.chapters.IndexOf(chapter);

        Debug.Log(
            "Chapter Started: " + chapter.chapterName
        );

        OnChapterStarted?.Invoke(chapter);

        SaveStoryProgress();
    }

    public void CompleteCurrentChapter()
    {
        if (CurrentChapter == null)
        {
            Debug.LogWarning("No active chapter to complete!");
            return;
        }

        string completedID = CurrentChapter.chapterID;

        if (!IsChapterCompleted(completedID))
        {
            List<string> completed =
                new List<string>(
                    storyProgress.completedChapterIDs
                );

            completed.Add(completedID);

            storyProgress.completedChapterIDs =
                completed.ToArray();
        }

        StoryChapter completedChapter = CurrentChapter;

        Debug.Log(
            "Chapter Completed: " + completedChapter.chapterName
        );

        OnChapterCompleted?.Invoke(completedChapter);

        UnlockNextChapter();
    }

    public void ResetForNewGame()
    {
        storyProgress = new StoryProgress
        {
            completedChapterIDs = new string[0],
            completedDialogueIDs = new string[0]
        };
        CurrentChapter = null;

        if (storyData != null && storyData.chapters != null && storyData.chapters.Count > 0)
            StartFirstChapter();
        else
            SaveStoryProgress();
    }

    private void UnlockNextChapter()
    {
        int nextIndex =
            storyProgress.currentChapterIndex + 1;

        if (nextIndex >= storyData.chapters.Count)
        {
            CurrentChapter = null;
            storyProgress.currentChapterID = "";
            storyProgress.currentChapterIndex = -1;

            Debug.Log("Main Story Completed!");

            SaveStoryProgress();
            return;
        }

        StoryChapter nextChapter = storyData.chapters[nextIndex];

        if (nextChapter == null)
        {
            Debug.LogError("Next chapter is missing!");
            return;
        }

        StartChapter(nextChapter);
    }

    public bool IsChapterCompleted(string chapterID)
    {
        if (storyProgress == null ||
            storyProgress.completedChapterIDs == null)
        {
            return false;
        }

        return Array.Exists(
            storyProgress.completedChapterIDs,
            id => id == chapterID
        );
    }

    public StoryChapter GetCurrentChapter()
    {
        return CurrentChapter;
    }

    private void SaveStoryProgress()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogWarning(
                "StoryManager: SaveManager not found!"
            );
            return;
        }

        if (SaveManager.Instance.Data == null)
        {
            Debug.LogError(
                "StoryManager: Save data is missing!"
            );
            return;
        }

        SaveManager.Instance.Data.storyProgress = storyProgress;

        SaveManager.Instance.SaveGame();

        Debug.Log("Story Progress Saved Successfully!");
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -=
                HandleDialogueEnded;
        }

        if (Instance == this)
            Instance = null;
    }

    private void HandleDialogueEnded(DialogueData dialogue)
    {
        if (dialogue == null)
            return;

        MarkDialogueCompleted(dialogue.dialogueID);
    }

    public void MarkDialogueCompleted(string dialogueID)
    {
        if (string.IsNullOrEmpty(dialogueID))
        {
            Debug.LogWarning(
                "StoryManager: Invalid Dialogue ID!"
            );
            return;
        }

        if (storyProgress == null)
        {
            Debug.LogError(
                "StoryManager: Story Progress is missing!"
            );
            return;
        }

        if (storyProgress.completedDialogueIDs == null)
        {
            storyProgress.completedDialogueIDs =
                new string[0];
        }

        if (Array.Exists(
            storyProgress.completedDialogueIDs,
            id => id == dialogueID))
        {
            Debug.Log(
                "Dialogue already completed: " + dialogueID
            );
            return;
        }

        List<string> completedDialogues =
            new List<string>(
                storyProgress.completedDialogueIDs
            );

        completedDialogues.Add(dialogueID);

        storyProgress.completedDialogueIDs =
            completedDialogues.ToArray();

        SaveStoryProgress();

        Debug.Log(
            "Dialogue Progress Saved: " + dialogueID
        );
    }

    public bool IsDialogueCompleted(string dialogueID)
    {
        if (storyProgress == null ||
            storyProgress.completedDialogueIDs == null)
        {
            return false;
        }

        return Array.Exists(
            storyProgress.completedDialogueIDs,
            id => id == dialogueID
        );
    }


    [ContextMenu("Testing/Reset Liem Dialogues")]
    public void ResetLiemDialoguesForTesting()
    {
        if (storyProgress == null)
        {
            Debug.LogError("Story Progress is missing!");
            return;
        }

        if (storyProgress.completedDialogueIDs == null)
        {
            storyProgress.completedDialogueIDs = new string[0];
        }

        List<string> dialogues = new List<string>(
            storyProgress.completedDialogueIDs
        );

        dialogues.Remove("DIALOGUE_001");
        dialogues.Remove("DIALOGUE_002");
        dialogues.Remove("DIALOGUE_003");

        storyProgress.completedDialogueIDs = dialogues.ToArray();

        SaveStoryProgress();

        Debug.Log("Liem dialogue progress reset successfully!");
    }


}
