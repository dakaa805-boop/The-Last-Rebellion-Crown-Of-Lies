
using System;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private ItemUsageSystem itemUsage;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private ItemTooltipUI tooltipUI;
    [SerializeField] private RelicTooltipUI relicTooltipUI;

    private InventorySlotUI[] slotUI;
    private InventorySlotUI selectedSlot;
    public event System.Action<ItemData> OnEquipmentSelected;
    public event Action<ItemData> OnRelicSelected;

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshInventory;
        }

        // Refresh hanya jika slot sudah dibuat.
        if (slotUI != null && inventory != null)
        {
            RefreshInventory();
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshInventory;
        }
    }

    private void Start()
    {
        if (inventory == null ||
            itemUsage == null ||
            slotContainer == null ||
            slotPrefab == null)
        {
            Debug.LogError(
                "InventoryUI references are incomplete!"
            );
            return;
        }

        CreateSlots();
        RefreshInventory();
    }

    private void CreateSlots()
    {
        int slotCount = inventory.Slots.Count;

        slotUI = new InventorySlotUI[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            slotUI[i] = Instantiate(
                slotPrefab,
                slotContainer
            );

            slotUI[i].SetTooltip(tooltipUI);
            slotUI[i].SetRelicTooltip(relicTooltipUI);
            slotUI[i].OnSlotSelected += SelectSlot;
            slotUI[i].OnEquipmentSelected += HandleEquipmentSelected;
            slotUI[i].OnRelicSelected += HandleRelicSelected;
            slotUI[i].ClearSlot();
        }

        Debug.Log("Created " + slotCount + " inventory slots.");
    }

    private void HandleEquipmentSelected(ItemData item)
    {
        OnEquipmentSelected?.Invoke(item);

        Debug.Log("Inventory selected equipment: " + item.itemName);
    }

    private void HandleRelicSelected(ItemData item)
    {
        OnRelicSelected?.Invoke(item);

        Debug.Log(
            "Inventory selected relic: " + item.itemName
        );
    }

    public void RefreshInventory()
    {
        Debug.Log("INVENTORY UI REFRESH CALLED");

        if (slotUI == null || inventory == null)
        {
            Debug.LogWarning(
                "Inventory UI belum siap atau Inventory kosong!"
            );
            return;
        }

        Debug.Log("Inventory ID: " + inventory.GetEntityId());

        for (int i = 0; i < slotUI.Length; i++)
        {
            slotUI[i].UpdateSlot(
                inventory.Slots[i],
                itemUsage
            );
            if (selectedSlot != null && !selectedSlot.HasItem)
            {
                selectedSlot.SetSelected(false);
                selectedSlot = null;
            }
        }
        Debug.Log("InventoryUI ID: " + inventory.GetEntityId());
    }
    public void SetTooltip(ItemTooltipUI tooltip)
    {
        tooltipUI = tooltip;
    }
    public void SelectSlot(InventorySlotUI slot)
    {
        if (slot == null)
            return;

        if (selectedSlot != null)
            selectedSlot.SetSelected(false);

        selectedSlot = slot;
        selectedSlot.SetSelected(true);
    }
}
