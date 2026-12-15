
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [Header("Equipment Slots")]
    [SerializeField]
    private List<EquipmentSlot> equipmentSlots = new List<EquipmentSlot>();

    [SerializeField] private EquipmentData[] startingEquipment;

    private CharacterStats characterStats;

    private void Awake()
    {
        characterStats = GetComponent<CharacterStats>();
        InitializeSlots();
    }

    private void Start()
    {
        RecalculateEquipmentStats();

        Debug.Log("Initial Equipment Stats Applied!");
    }

    private void InitializeSlots()
    {
        foreach (EquipmentType type in System.Enum.GetValues(typeof(EquipmentType)))
        {
            bool slotExists = equipmentSlots.Exists(s => s.slotType == type);

            if (!slotExists)
            {
                equipmentSlots.Add(new EquipmentSlot
                {
                    slotType = type,
                    equippedItem = null
                });
            }
        }
    }

    public EquipmentData GetEquippedItem(EquipmentType type)
    {
        EquipmentSlot slot = equipmentSlots.Find(s => s.slotType == type);
        return slot != null ? slot.equippedItem : null;
    }

    public bool EquipFromInventory(ItemData item, InventorySystem inventory)
    {
        if (item == null || inventory == null)
            return false;

        EquipmentData equipment = item.equipmentData;

        if (item.itemType != ItemType.Equipment || equipment == null)
        {
            Debug.LogWarning("Invalid equipment item!");
            return false;
        }

        if (inventory.GetItemCount(item) < 1)
        {
            Debug.LogWarning("Equipment not found in inventory!");
            return false;
        }

        EquipmentSlot slot = equipmentSlots.Find(
            s => s.slotType == equipment.equipmentType
        );

        if (slot == null)
            return false;

        EquipmentData previousEquipment = slot.equippedItem;
        ItemData previousItem = previousEquipment != null
            ? previousEquipment.inventoryItem
            : null;

        // Check whether the old equipment can be returned.
        if (previousEquipment != null)
        {
            if (previousItem == null)
            {
                Debug.LogError("Previous equipment has no Inventory Item reference!");
                return false;
            }

            if (!inventory.AddItemCapacityCheck(previousItem, 1))
            {
                Debug.LogWarning("Inventory is full!");
                return false;
            }
        }

        // Remove the selected item first.
        if (!inventory.RemoveItem(item, 1))
            return false;

        // Return the previous equipment.
        if (previousItem != null)
        {
            if (!inventory.AddItem(previousItem, 1))
            {
                inventory.AddItem(item, 1);
                Debug.LogError("Could not return previous equipment!");
                return false;
            }
        }

        slot.Equip(equipment);
        RecalculateEquipmentStats();
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveGame();

        Debug.Log("Equipped from inventory: " + equipment.equipmentName);

        return true;
    }

    public bool UnequipToInventory(EquipmentType type, InventorySystem inventory)
    {
        if (inventory == null)
            return false;

        EquipmentSlot slot = equipmentSlots.Find(s => s.slotType == type);

        if (slot == null || slot.IsEmpty())
            return false;

        EquipmentData equipment = slot.equippedItem;
        ItemData inventoryItem = equipment.inventoryItem;

        if (inventoryItem == null)
        {
            Debug.LogError("Equipment has no Inventory Item reference!");
            return false;
        }

        // Add to inventory before removing from equipment.
        if (!inventory.AddItem(inventoryItem, 1))
            return false;

        slot.Unequip();
        RecalculateEquipmentStats();
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveGame();

        Debug.Log("Unequipped to inventory: " + equipment.equipmentName);

        return true;
    }

    private void RecalculateEquipmentStats()
    {
        if (characterStats == null)
            return;

        int health = 0;
        int attack = 0;
        int magic = 0;
        int defense = 0;
        float movementSpeed = 0f;

        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot.IsEmpty())
                continue;

            EquipmentData item = slot.equippedItem;

            health += item.bonusHealth;
            attack += item.bonusAttackDamage;
            magic += item.bonusMagicDamage;
            defense += item.bonusDefense;
            movementSpeed += item.bonusMovementSpeed;
        }

        characterStats.SetEquipmentBonuses(
            health,
            attack,
            magic,
            defense,
            movementSpeed
        );
        
        Debug.Log(
            $"Equipment Stats Applied | " +
            $"Attack Bonus: {attack} | " +
            $"Attack Bonus: {movementSpeed} | " +
            $"Final Attack: {characterStats.AttackDamage} | " +
            $"Final Attack: {characterStats.MovementSpeed}"
        );
    }

    public List<SavedEquipmentSlot> CaptureEquipment()
    {
        List<SavedEquipmentSlot> result = new List<SavedEquipmentSlot>();
        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot == null || slot.IsEmpty() || slot.equippedItem == null)
                continue;

            result.Add(new SavedEquipmentSlot
            {
                slotType = (int)slot.slotType,
                equipmentID = slot.equippedItem.equipmentID
            });
        }

        return result;
    }

    public void RestoreEquipment(IReadOnlyList<SavedEquipmentSlot> savedSlots)
    {
        InitializeSlots();
        foreach (EquipmentSlot slot in equipmentSlots)
            slot.Unequip();

        ItemDataCatalog catalog = ItemDataCatalog.Instance;
        if (savedSlots != null && catalog != null)
        {
            foreach (SavedEquipmentSlot saved in savedSlots)
            {
                if (saved == null || !System.Enum.IsDefined(typeof(EquipmentType), saved.slotType))
                    continue;

                EquipmentData equipment = catalog.FindEquipment(saved.equipmentID);
                EquipmentType type = (EquipmentType)saved.slotType;
                EquipmentSlot slot = equipmentSlots.Find(candidate => candidate.slotType == type);
                if (equipment == null || slot == null || equipment.equipmentType != type)
                {
                    Debug.LogWarning("Saved equipment could not be restored: " + saved.equipmentID);
                    continue;
                }

                slot.Equip(equipment);
            }
        }

        RecalculateEquipmentStats();
    }

    public void ResetForNewGame()
    {
        InitializeSlots();
        foreach (EquipmentSlot slot in equipmentSlots)
            slot.Unequip();

        if (startingEquipment != null)
        {
            foreach (EquipmentData equipment in startingEquipment)
            {
                if (equipment == null)
                    continue;

                EquipmentSlot slot = equipmentSlots.Find(
                    candidate => candidate.slotType == equipment.equipmentType);
                if (slot != null)
                    slot.Equip(equipment);
            }
        }

        RecalculateEquipmentStats();
    }
}
