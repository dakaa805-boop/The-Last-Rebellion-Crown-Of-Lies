using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataCatalog", menuName = "The Last Rebellion, Crown of Lies/Item Catalog")]
public class ItemDataCatalog : ScriptableObject
{
    private static ItemDataCatalog instance;

    [SerializeField] private ItemData[] items;
    private Dictionary<string, ItemData> byId;

    public static ItemDataCatalog Instance
    {
        get
        {
            if (instance == null)
                instance = Resources.Load<ItemDataCatalog>("ItemDataCatalog");

            return instance;
        }
    }

    public ItemData FindItem(string itemID)
    {
        if (string.IsNullOrWhiteSpace(itemID))
            return null;

        BuildLookup();
        return byId.TryGetValue(itemID, out ItemData item) ? item : null;
    }

    public EquipmentData FindEquipment(string equipmentID)
    {
        if (string.IsNullOrWhiteSpace(equipmentID) || items == null)
            return null;

        foreach (ItemData item in items)
        {
            if (item != null && item.equipmentData != null &&
                item.equipmentData.equipmentID == equipmentID)
                return item.equipmentData;
        }

        return null;
    }

    private void BuildLookup()
    {
        if (byId != null)
            return;

        byId = new Dictionary<string, ItemData>();
        if (items == null)
            return;

        foreach (ItemData item in items)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.itemID))
                continue;

            if (byId.ContainsKey(item.itemID))
            {
                Debug.LogError("Duplicate itemID in ItemDataCatalog: " + item.itemID);
                continue;
            }

            byId.Add(item.itemID, item);
        }
    }
}
