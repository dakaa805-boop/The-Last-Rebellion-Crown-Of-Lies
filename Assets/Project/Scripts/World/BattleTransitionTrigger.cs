using UnityEngine;

public class BattleTransitionTrigger : MonoBehaviour
{
    [Header("Destination")]
    [SerializeField]
    private string targetScene =
        "ForsakenWoods_Battle_01";

    [SerializeField]
    private string targetSpawnPoint =
        "PlayerSpawnPoint";

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (AreaTransitionManager.Instance == null)
        {
            Debug.LogError("AreaTransitionManager tidak ditemukan!");
            return;
        }

        hasTriggered = true;

        AreaTransitionManager.Instance.TransitionToScene(
            targetScene,
            targetSpawnPoint
        );
    }
}