
using System;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int inventorySize = 20;

    [Header("Inventory Slots")]
    [SerializeField] private List<InventorySlot> slots =
        new List<InventorySlot>();

    public IReadOnlyList<InventorySlot> Slots => slots;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        inventorySize = Mathf.Max(1, inventorySize);

        while (slots.Count < inventorySize)
        {
            slots.Add(new InventorySlot());
        }

        if (slots.Count > inventorySize)
        {
            slots.RemoveRange(
                inventorySize,
                slots.Count - inventorySize
            );
        }
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0 || item.maxStack <= 0)
            return false;

        // Calculate available capacity.
        int availableSpace = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty())
                availableSpace += item.maxStack;
            else if (slot.item == item)
                availableSpace += slot.RemainingSpace();
        }

        // Reject if the inventory cannot fit everything.
        if (availableSpace < amount)
        {
            Debug.LogWarning("Not enough inventory space!");
            return false;
        }

        // Fill existing stacks first.
        foreach (InventorySlot slot in slots)
        {
            if (!slot.CanStack(item))
                continue;

            int added = Mathf.Min(
                amount,
                slot.RemainingSpace()
            );

            slot.quantity += added;
            amount -= added;

            if (amount <= 0)
                break;
        }

        // Fill empty slots.
        foreach (InventorySlot slot in slots)
        {
            if (amount <= 0)
                break;

            if (!slot.IsEmpty())
                continue;

            int added = Mathf.Min(amount, item.maxStack);

            slot.item = item;
            slot.quantity = added;
            amount -= added;
        }

        OnInventoryChanged?.Invoke();

        Debug.Log("Item added: " + item.itemName);

        return true;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        // Check total quantity first.
        int total = GetItemCount(item);

        if (total < amount)
        {
            Debug.LogWarning("Not enough items to remove!");
            return false;
        }

        // Remove items from slots.
        foreach (InventorySlot slot in slots)
        {
            if (amount <= 0)
                break;

            if (slot.item != item)
                continue;

            int removed = Mathf.Min(
                amount,
                slot.quantity
            );

            slot.quantity -= removed;
            amount -= removed;

            if (slot.quantity <= 0)
                slot.Clear();
        }

        OnInventoryChanged?.Invoke();

        Debug.Log("Item removed: " + item.itemName);

        return true;
    }


    public bool AddItemCapacityCheck(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0 || item.maxStack <= 0)
            return false;

        int availableSpace = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty())
            {
                availableSpace += item.maxStack;
            }
            else if (slot.item == item)
            {
                availableSpace += slot.RemainingSpace();
            }

            if (availableSpace >= amount)
                return true;
        }

        return availableSpace >= amount;
    }

    public int GetItemCount(ItemData item)
    {
        if (item == null)
            return 0;

        int total = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.item == item)
                total += slot.quantity;
        }

        return total;
    }

    public List<SavedInventoryStack> CaptureItems()
    {
        List<SavedInventoryStack> result = new List<SavedInventoryStack>();
        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty() || string.IsNullOrWhiteSpace(slot.item.itemID))
                continue;

            result.Add(new SavedInventoryStack
            {
                itemID = slot.item.itemID,
                quantity = slot.quantity
            });
        }

        return result;
    }

    public void RestoreItems(IReadOnlyList<SavedInventoryStack> savedItems)
    {
        InitializeInventory();
        foreach (InventorySlot slot in slots)
            slot.Clear();

        if (savedItems == null)
        {
            OnInventoryChanged?.Invoke();
            return;
        }

        ItemDataCatalog catalog = ItemDataCatalog.Instance;
        foreach (SavedInventoryStack saved in savedItems)
        {
            if (saved == null || saved.quantity <= 0)
                continue;

            ItemData item = catalog != null ? catalog.FindItem(saved.itemID) : null;
            if (item == null)
            {
                Debug.LogWarning("Saved inventory item is missing from the catalog: " + saved.itemID);
                continue;
            }

            if (!AddItem(item, saved.quantity))
                Debug.LogWarning("Saved item did not fit the current inventory: " + saved.itemID);
        }

        OnInventoryChanged?.Invoke();
    }
}
