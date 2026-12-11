
using System;

[Serializable]
public class StoryProgress
{
    public string currentChapterID;
    public int currentChapterIndex;

    public string[] completedChapterIDs;

    // Dialogue Progress
    public string[] completedDialogueIDs;
}
