using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "NewStoryData",
    menuName = "The Last Rebellion, Crown of Lies/Story/Story Data"
)]
public class StoryData : ScriptableObject
{
    [Header("Story Information")]
    public string storyID;
    public string storyName;

    [Header("Chapters")]
    public List<StoryChapter> chapters = new List<StoryChapter>();
}