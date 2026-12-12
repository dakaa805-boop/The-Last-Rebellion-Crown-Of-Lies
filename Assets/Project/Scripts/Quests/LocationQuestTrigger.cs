
using UnityEngine;

public class LocationQuestTrigger : MonoBehaviour
{
    [Header("Quest Settings")]
    [SerializeField] private string targetID = "LOCATION_FOREST";

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (QuestManager.Instance == null)
        {
            Debug.LogError("QuestManager not found!");
            return;
        }

        QuestManager.Instance.AddObjectiveProgress(
            targetID,
            QuestObjectiveType.ReachLocation,
            1
        );

        hasTriggered = true;

        Debug.Log("Forest location objective completed!");
    }
}
