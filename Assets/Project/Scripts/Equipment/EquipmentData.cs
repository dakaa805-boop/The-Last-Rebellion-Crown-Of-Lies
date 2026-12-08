
using UnityEngine;

public enum EquipmentType
{
    Weapon,
    Helmet,
    Armor,
    Boots,
    Accessory
}

[CreateAssetMenu(
    fileName = "NewEquipment",
    menuName = "The Last Rebellion, Crown of Lies/ Equipment Data"
)]
public class EquipmentData : ScriptableObject
{
    [Header("Basic Information")]
    public string equipmentID;
    public string equipmentName;

    [TextArea(3, 5)]
    public string description;

    [Header("Equipment Settings")]
    public EquipmentType equipmentType;
    public Sprite icon;

    [Header("Stat Bonuses")]
    public int bonusHealth;
    public int bonusAttackDamage;
    public int bonusMagicDamage;
    public int bonusDefense;

    public float bonusMovementSpeed;

    [Header("Inventory Integration")]
    public ItemData inventoryItem;
}
