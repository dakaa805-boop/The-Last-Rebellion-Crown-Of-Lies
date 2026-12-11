using UnityEngine;

public class StoryDebugTester : MonoBehaviour
{
    [SerializeField] private StoryManager storyManager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F6))
        {
            if (storyManager == null)
            {
                Debug.LogError(
                    "StoryDebugTester: StoryManager is missing!"
                );
                return;
            }

            if (storyManager.CurrentChapter == null)
            {
                Debug.Log(
                    "Story already completed. No active chapter."
                );
                return;
            }

            storyManager.CompleteCurrentChapter();
        }
    }
}