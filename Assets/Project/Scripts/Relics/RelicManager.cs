
using UnityEngine;

public class RelicManager : MonoBehaviour
{
    private const int RELIC_SLOT_COUNT = 2;

    [Header("Equipped Relics")]
    [SerializeField]
    private ItemData[] equippedRelics =
        new ItemData[RELIC_SLOT_COUNT];

    private CharacterStats characterStats;

    private int activeRelicSlotIndex = -1;

    public bool IsActiveAbilityEnabled =>
        activeRelicSlotIndex >= 0;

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

    public ItemData GetEquippedRelic(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return null;

        return equippedRelics[slotIndex];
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
                "Relic ItemData should have Max Stack set to 1!");
            return false;
        }

        if (inventory.GetItemCount(item) < 1)
            return false;

        if (!inventory.RemoveItem(item, 1))
            return false;

        equippedRelics[slotIndex] = item;

        RecalculateRelicStats();
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveGame();

        Debug.Log(
            $"Equipped Relic: {item.relicData.relicName} " +
            $"in Slot {slotIndex + 1}");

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

        // Pastikan inventory menerima item terlebih dahulu.
        if (!inventory.AddItem(item, 1))
        {
            Debug.LogWarning(
                "Cannot unequip relic: Inventory full!");
            return false;
        }

        // Jika Relic aktif dilepas, nonaktifkan bonusnya.
        if (activeRelicSlotIndex == slotIndex)
            DeactivateActiveRelic();

        equippedRelics[slotIndex] = null;

        RecalculateRelicStats();
        if (SaveManager.Instance != null)
            SaveManager.Instance.SaveGame();

        Debug.Log(
            $"Unequipped Relic: {item.relicData.relicName}");

        return true;
    }

    public bool ToggleActiveAbility()
    {
        if (IsActiveAbilityEnabled)
        {
            DeactivateActiveRelic();
            return true;
        }

        for (int i = 0; i < equippedRelics.Length; i++)
        {
            ItemData item = equippedRelics[i];

            if (item == null || item.relicData == null)
                continue;

            if (!item.relicData.hasActiveAbility)
                continue;

            ActivateRelic(i);
            return true;
        }

        Debug.LogWarning(
            "No equipped Relic with an active ability found!");

        return false;
    }

    private void ActivateRelic(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return;

        ItemData item = equippedRelics[slotIndex];

        if (item == null || item.relicData == null)
            return;

        RelicData relic = item.relicData;

        if (!relic.hasActiveAbility)
            return;

        activeRelicSlotIndex = slotIndex;

        characterStats.SetActiveRelicBonuses(
            relic.activeBonusHealth,
            relic.activeBonusAttackDamage,
            relic.activeBonusMagicDamage,
            relic.activeBonusDefense,
            relic.activeBonusMovementSpeed
        );

        Debug.Log(
            $"ACTIVE RELIC ENABLED: {relic.relicName}");
    }

    public void DeactivateActiveRelic()
    {
        if (!IsActiveAbilityEnabled)
            return;

        activeRelicSlotIndex = -1;

        characterStats.SetActiveRelicBonuses(
            0, 0, 0, 0, 0f
        );

        Debug.Log("ACTIVE RELIC DISABLED");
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
            $"Relic Passive Stats | " +
            $"HP: +{health} | " +
            $"Attack: +{attack} | " +
            $"Magic: +{magic} | " +
            $"Defense: +{defense} | " +
            $"Speed: +{movementSpeed}");
    }

    public System.Collections.Generic.List<SavedRelicSlot> CaptureRelics()
    {
        System.Collections.Generic.List<SavedRelicSlot> result =
            new System.Collections.Generic.List<SavedRelicSlot>();

        for (int i = 0; i < equippedRelics.Length; i++)
        {
            ItemData item = equippedRelics[i];
            if (item == null || string.IsNullOrWhiteSpace(item.itemID))
                continue;

            result.Add(new SavedRelicSlot { slotIndex = i, itemID = item.itemID });
        }

        return result;
    }

    public void RestoreRelics(System.Collections.Generic.IReadOnlyList<SavedRelicSlot> savedSlots)
    {
        DeactivateActiveRelic();
        for (int i = 0; i < equippedRelics.Length; i++)
            equippedRelics[i] = null;

        ItemDataCatalog catalog = ItemDataCatalog.Instance;
        if (savedSlots != null && catalog != null)
        {
            foreach (SavedRelicSlot saved in savedSlots)
            {
                if (saved == null || !IsValidSlot(saved.slotIndex))
                    continue;

                ItemData item = catalog.FindItem(saved.itemID);
                if (item == null || item.itemType != ItemType.Relic || item.relicData == null)
                {
                    Debug.LogWarning("Saved relic could not be restored: " + saved.itemID);
                    continue;
                }

                equippedRelics[saved.slotIndex] = item;
            }
        }

        RecalculateRelicStats();
    }

    public void ResetForNewGame()
    {
        DeactivateActiveRelic();
        for (int i = 0; i < equippedRelics.Length; i++)
            equippedRelics[i] = null;
        RecalculateRelicStats();
    }
}
