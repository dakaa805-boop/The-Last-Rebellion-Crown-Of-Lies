
using System;
using UnityEngine;

[Serializable]
public class EquipmentSlot
{
    public EquipmentType slotType;
    public EquipmentData equippedItem;
    public ItemData inventoryItem;

    public bool IsEmpty()
    {
        return equippedItem == null;
    }

    public void Equip(
        EquipmentData equipment,
        ItemData sourceItem)
    {
        equippedItem = equipment;
        inventoryItem = sourceItem;
    }

    public void Unequip()
    {
        equippedItem = null;
        inventoryItem = null;
    }
}
