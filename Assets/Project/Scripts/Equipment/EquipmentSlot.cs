
using System;
using UnityEngine;

[Serializable]
public class EquipmentSlot
{
    public EquipmentType slotType;
    public EquipmentData equippedItem;

    public bool IsEmpty()
    {
        return equippedItem == null;
    }

    public void Equip(EquipmentData equipment)
    {
        equippedItem = equipment;
    }

    public void Unequip()
    {
        equippedItem = null;
    }
}
