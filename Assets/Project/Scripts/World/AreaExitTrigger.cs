
using UnityEngine;

public class AreaExitTrigger : MonoBehaviour
{
    [Header("Barrier Requirement")]
    [SerializeField] private BarrierController barrierController;

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (barrierController == null)
        {
            Debug.LogError("BarrierController belum di-assign!");
            return;
        }

        if (!barrierController.IsOpen)
        {
            Debug.Log("Forest exit masih tertutup!");
            return;
        }

        if (AreaTransitionManager.Instance == null)
        {
            Debug.LogError("AreaTransitionManager tidak ditemukan!");
            return;
        }

        hasTriggered = true;

        AreaTransitionManager.Instance.TransitionToNextArea();
    }
}
