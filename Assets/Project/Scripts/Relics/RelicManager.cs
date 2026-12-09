
using UnityEngine;

public class RelicManager : MonoBehaviour
{
    private const int RELIC_SLOT_COUNT = 2;

    [Header("Equipped Relics")]
    [SerializeField]
    private ItemData[] equippedRelics =
        new ItemData[RELIC_SLOT_COUNT];

    private CharacterStats characterStats;

    public ItemData GetEquippedRelic(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return null;

        return equippedRelics[slotIndex];
    }

    private void Awake()
    {
        characterStats = GetComponent<CharacterStats>();

        if (equippedRelics == null ||
            equippedRelics.Length != RELIC_SLOT_COUNT)
        {
            equippedRelics = new ItemData[RELIC_SLOT_COUNT];
        }
    }

    private void Start()
    {
        RecalculateRelicStats();
    }

    private bool IsValidSlot(int slotIndex)
    {
        return slotIndex >= 0 &&
               slotIndex < RELIC_SLOT_COUNT;
    }

    public bool IsRelicEquipped(RelicData relic)
    {
        if (relic == null)
            return false;

        foreach (ItemData item in equippedRelics)
        {
            if (item != null && item.relicData == relic)
                return true;
        }

        return false;
    }

    public bool EquipFromInventory(
        ItemData item,
        int slotIndex,
        InventorySystem inventory)
    {
        if (item == null || inventory == null)
            return false;

        if (!IsValidSlot(slotIndex))
            return false;

        if (item.itemType != ItemType.Relic ||
            item.relicData == null)
        {
            Debug.LogWarning("Invalid relic item!");
            return false;
        }

        if (equippedRelics[slotIndex] != null)
        {
            Debug.LogWarning("Relic slot is already occupied!");
            return false;
        }

        if (IsRelicEquipped(item.relicData))
        {
            Debug.LogWarning("This relic is already equipped!");
            return false;
        }

        if (item.maxStack != 1)
        {
            Debug.LogWarning(
                "Relic ItemData should have Max Stack set to 1!"
            );
            return false;
        }

        if (inventory.GetItemCount(item) < 1)
            return false;

        if (!inventory.RemoveItem(item, 1))
            return false;

        equippedRelics[slotIndex] = item;

        RecalculateRelicStats();

        Debug.Log(
            $"Equipped Relic: {item.relicData.relicName} " +
            $"in Slot {slotIndex + 1}"
        );

        return true;
    }

    public bool UnequipToInventory(
        int slotIndex,
        InventorySystem inventory)
    {
        if (inventory == null || !IsValidSlot(slotIndex))
            return false;

        ItemData item = equippedRelics[slotIndex];

        if (item == null)
            return false;

        // Return relic to inventory before removing it.
        if (!inventory.AddItem(item, 1))
        {
            Debug.LogWarning("Cannot unequip relic: Inventory full!");
            return false;
        }

        equippedRelics[slotIndex] = null;

        RecalculateRelicStats();

        Debug.Log(
            $"Unequipped Relic: {item.relicData.relicName}"
        );

        return true;
    }

    private void RecalculateRelicStats()
    {
        if (characterStats == null)
            return;

        int health = 0;
        int attack = 0;
        int magic = 0;
        int defense = 0;
        float movementSpeed = 0f;

        foreach (ItemData item in equippedRelics)
        {
            if (item == null || item.relicData == null)
                continue;

            RelicData relic = item.relicData;

            health += relic.bonusHealth;
            attack += relic.bonusAttackDamage;
            magic += relic.bonusMagicDamage;
            defense += relic.bonusDefense;
            movementSpeed += relic.bonusMovementSpeed;
        }

        characterStats.SetRelicBonuses(
            health,
            attack,
            magic,
            defense,
            movementSpeed
        );

        Debug.Log(
            $"Relic Stats Applied | " +
            $"HP: +{health} | " +
            $"Attack: +{attack} | " +
            $"Magic: +{magic} | " +
            $"Defense: +{defense} | " +
            $"Speed: +{movementSpeed}"
        );
    }
}
