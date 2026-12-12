
using UnityEngine;

public class BarrierController : MonoBehaviour
{
    [Header("Barrier Components")]
    [SerializeField] private Collider2D barrierCollider;
    [SerializeField] private SpriteRenderer barrierRenderer;

    private bool isOpen;

    private void Awake()
    {
        // Barrier tertutup ketika area dimulai.
        isOpen = false;

        if (barrierCollider != null)
            barrierCollider.enabled = true;

        if (barrierRenderer != null)
            barrierRenderer.enabled = true;
    }

    public void OpenBarrier()
    {
        if (isOpen)
            return;

        isOpen = true;

        if (barrierCollider != null)
            barrierCollider.enabled = false;

        if (barrierRenderer != null)
            barrierRenderer.enabled = false;

        Debug.Log("FOREST BARRIER OPENED!");
    }

    public bool IsOpen => isOpen;
}
