
using System.Collections.Generic;
using UnityEngine;
using System;

public class EquipmentManager : MonoBehaviour
{
    [Header("Equipment Slots")]
    [SerializeField]
    private List<EquipmentSlot> equipmentSlots =
        new List<EquipmentSlot>();

    [Header("Testing")]
    [SerializeField] private EquipmentData testSword;
    [SerializeField] private EquipmentData testRobe;

    [SerializeField] private ItemData testSwordItem;
    [SerializeField] private ItemData testRobeItem;

    public event Action OnEquipmentChanged;

    private CharacterStats characterStats;

    private void Awake()
    {
        characterStats = GetComponent<CharacterStats>();
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        foreach (EquipmentType type in
                 System.Enum.GetValues(typeof(EquipmentType)))
        {
            bool slotExists = equipmentSlots.Exists(
                s => s.slotType == type
            );

            if (!slotExists)
            {
                equipmentSlots.Add(new EquipmentSlot
                {
                    slotType = type,
                    equippedItem = null,
                    inventoryItem = null
                });
            }
        }
    }

    public EquipmentData GetEquippedItem(EquipmentType type)
    {
        EquipmentSlot slot = equipmentSlots.Find(
            s => s.slotType == type
        );

        return slot != null ? slot.equippedItem : null;
    }
    public ItemData GetEquippedInventoryItem(EquipmentType type)
    {
        EquipmentSlot slot = equipmentSlots.Find(
            s => s.slotType == type
        );

        return slot != null ? slot.inventoryItem : null;
    }

   public bool EquipItem(EquipmentData equipment, ItemData sourceItem)
    {
        if (equipment == null)
        {
            Debug.LogError("EquipmentData kosong!");
            return false;
        }

        if (sourceItem == null)
        {
            Debug.LogError("ItemData kosong!");
            return false;
        }

        EquipmentSlot slot = equipmentSlots.Find(
            s => s.slotType == equipment.equipmentType
        );

        if (slot == null)
        {
            Debug.LogWarning("Equipment slot not found!");
            return false;
        }

        slot.Equip(equipment, sourceItem);

        Debug.Log("Equipment dipasang: " + equipment.equipmentName);

        RecalculateEquipmentStats();
        OnEquipmentChanged?.Invoke();

        return true;
    }

    public void UnequipItem(EquipmentType type)
    {
        EquipmentSlot slot = equipmentSlots.Find(
            s => s.slotType == type
        );

        if (slot == null || slot.IsEmpty())
            return;

        Debug.Log("Unequipped: " + slot.equippedItem.equipmentName);

        slot.Unequip();

        RecalculateEquipmentStats();
        OnEquipmentChanged?.Invoke();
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

        Debug.Log(
            $"Equipment Bonus -> HP: {health}, " +
            $"Attack: {attack}, Magic: {magic}, Defense: {defense}"
        );

        characterStats.SetEquipmentBonuses(
            health,
            attack,
            magic,
            defense,
            movementSpeed
        );
    }

    [ContextMenu("Test Equip Items")]
    private void TestEquipItems()
    {
        Debug.Log("TEST EQUIP DIPANGGIL!");

        EquipItem(testSword, testSwordItem);
        EquipItem(testRobe, testRobeItem);
    }

    [ContextMenu("Test Unequip Sword")]
    private void TestUnequipSword()
    {
        UnequipItem(EquipmentType.Weapon);
    }
}
