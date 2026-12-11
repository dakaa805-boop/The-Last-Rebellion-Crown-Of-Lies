using UnityEngine;

[CreateAssetMenu(
    fileName = "NewStoryChapter",
    menuName = "The Last Rebellion, Crown of Lies/Story/Chapter"
)]
public class StoryChapter : ScriptableObject
{
    [Header("Chapter Information")]
    public string chapterID;
    public string chapterName;

    [TextArea(3, 6)]
    public string description;

    [Header("Chapter Order")]
    public int chapterNumber;

    [Header("Progression")]
    public bool isUnlocked;
    public bool isCompleted;
}