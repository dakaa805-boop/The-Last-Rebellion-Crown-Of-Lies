
using UnityEngine;

public class QuestDebugTester : MonoBehaviour
{
    [SerializeField] private QuestData testQuest;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7))
        {
            if (QuestManager.Instance != null)
                QuestManager.Instance.AcceptQuest(testQuest);
        }

        if (Input.GetKeyDown(KeyCode.F8))
        {
            if (QuestManager.Instance != null && testQuest != null)
            {
                QuestManager.Instance.CompleteQuest(
                    testQuest.questID
                );
            }
        }
    }
}
