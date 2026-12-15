
using UnityEngine;

public class SafeZoneShopAccess : MonoBehaviour
{
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        shopManager?.SetPlayerInSafeZone(true);

        Debug.Log("Player entered Safe Zone. Shop available.");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        shopManager?.SetPlayerInSafeZone(false);

        Debug.Log("Player left Safe Zone. Shop unavailable.");
    }
}
