
using UnityEngine;

public class QuestProgressDebugTester : MonoBehaviour
{
    private void Update()
    {
        if (QuestManager.Instance == null)
            return;

        // 1: Accept Quest
        if (Input.GetKeyDown(KeyCode.R))
        {
            QuestManager.Instance.AcceptQuest(
                testQuest
            );
        }

        // 2: Talk to Liem
        if (Input.GetKeyDown(KeyCode.T))
        {
            QuestManager.Instance.AddObjectiveProgress(
                "NPC_LIEM",
                QuestObjectiveType.TalkToNPC
            );
        }

        // 3: Kill Goblin
        if (Input.GetKeyDown(KeyCode.O))
        {
            QuestManager.Instance.AddObjectiveProgress(
                "ENEMY_GOBLIN",
                QuestObjectiveType.KillEnemy
            );
        }

        // 4: Reach Forest
        if (Input.GetKeyDown(KeyCode.P))
        {
            QuestManager.Instance.AddObjectiveProgress(
                "LOCATION_FOREST",
                QuestObjectiveType.ReachLocation
            );
        }
    }

    [SerializeField] private QuestData testQuest;
}
