
using UnityEngine;

public class ItemUsageSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMagic playerMagic;
    [SerializeField] private EquipmentManager equipmentManager;

    public bool UseItem(ItemData item)
    {
        if (item == null || inventory == null)
            return false;

        if (inventory.GetItemCount(item) <= 0)
        {
            Debug.LogWarning("Item tidak tersedia!");
            return false;
        }

        // Equipment
        if (item.itemType == ItemType.Equipment)
        {
            return EquipEquipmentItem(item);
        }

        // Consumable
        switch (item.itemID)
        {
            case "consumable_health_potion":

                if (playerHealth == null)
                    return false;

                if (playerHealth.currentHealth >= playerHealth.maxHealth)
                {
                    Debug.Log("HP masih penuh!");
                    return false;
                }

                playerHealth.Heal(50);
                break;

            case "consumable_mana_potion":

                if (playerMagic == null)
                    return false;

                if (playerMagic.CurrentMana >= playerMagic.MaxMana)
                {
                    Debug.Log("Mana masih penuh!");
                    return false;
                }

                playerMagic.RestoreMana(40);
                break;

            default:
                Debug.Log("Item ini belum bisa digunakan.");
                return false;
        }

        inventory.RemoveItem(item, 1);

        Debug.Log("Item digunakan: " + item.itemName);

        return true;
    }

    private bool EquipEquipmentItem(ItemData item)
    {
        if (equipmentManager == null)
        {
            Debug.LogError("EquipmentManager belum dipasang!");
            return false;
        }

        if (item.equipmentData == null)
        {
            Debug.LogError(
                "EquipmentData belum diisi pada Item: " + item.itemName
            );
            return false;
        }

        EquipmentData newEquipment = item.equipmentData;

        // Ambil equipment lama pada slot yang sama.
        ItemData oldItem = equipmentManager.GetEquippedInventoryItem(
            newEquipment.equipmentType
        );

        // Pastikan equipment lama bisa dikembalikan ke Inventory.
        if (oldItem != null)
        {
            if (!inventory.AddItem(oldItem, 1))
            {
                Debug.LogWarning(
                    "Inventory penuh! Equipment lama tidak bisa dikembalikan."
                );

                return false;
            }
        }

        // Hapus equipment baru dari Inventory.
        if (!inventory.RemoveItem(item, 1))
        {
            // Rollback: kembalikan equipment lama jika gagal.
            if (oldItem != null)
                inventory.RemoveItem(oldItem, 1);

            Debug.LogWarning("Gagal mengambil equipment dari Inventory!");

            return false;
        }

        // Pasang equipment baru.
        bool equipped = equipmentManager.EquipItem(
            newEquipment,
            item
        );

        if (!equipped)
        {
            // Rollback jika pemasangan gagal.
            inventory.AddItem(item, 1);

            if (oldItem != null)
                inventory.RemoveItem(oldItem, 1);

            Debug.LogError("Gagal memasang equipment!");

            return false;
        }

        Debug.Log("Berhasil memasang: " + newEquipment.equipmentName);

        return true;
    }

    public bool UnequipEquipment(EquipmentType type)
    {
        if (inventory == null || equipmentManager == null)
            return false;

        EquipmentData equipment = equipmentManager.GetEquippedItem(type);

        if (equipment == null)
            return false;

        ItemData sourceItem = equipmentManager.GetEquippedInventoryItem(type);

        if (sourceItem == null)
        {
            Debug.LogError("ItemData asal equipment tidak ditemukan!");
            return false;
        }

        // Masukkan kembali item sebelum mengosongkan slot.
        if (!inventory.AddItem(sourceItem, 1))
        {
            Debug.LogWarning("Inventory penuh! Tidak bisa melepas equipment.");
            return false;
        }

        equipmentManager.UnequipItem(type);

        Debug.Log("Berhasil melepas: " + equipment.equipmentName);

        return true;
    }
}
