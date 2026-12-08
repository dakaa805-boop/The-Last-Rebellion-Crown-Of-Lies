
using UnityEngine;

public enum ItemType
{
    Consumable,
    Material,
    Equipment,
    Special,
    Relic
}

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "The Last Rebellion, Crown of Lies/ Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public string itemID;
    public string itemName;

    [TextArea(3, 5)]
    public string description;

    [Header("Visual")]
    public Sprite icon;

    [Header("Item Settings")]
    public ItemType itemType;
    public int maxStack = 99;

    [Header("Rarity")]
    public ItemRarity rarity = ItemRarity.Common;

    [Header("Equipment Link")]
    public EquipmentData equipmentData;

    [Header("Relic Link")]
    public RelicData relicData;

    [Header("Shop Settings")]
    public int buyPrice = 0;
    public int sellPrice = 0;
}
