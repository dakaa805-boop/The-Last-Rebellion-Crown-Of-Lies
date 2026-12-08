
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRelic",
    menuName = "The Last Rebellion, Crown of Lies/ Relic Data"
)]
public class RelicData : ScriptableObject
{
    [Header("Basic Information")]
    public string relicID;
    public string relicName;

    [TextArea(3, 5)]
    public string description;

    [Header("Visual")]
    public Sprite icon;

    [Header("Stat Bonuses")]
    public int bonusHealth;
    public int bonusAttackDamage;
    public int bonusMagicDamage;
    public int bonusDefense;
    public float bonusMovementSpeed;

    [Header("Special Ability")]
    [TextArea(3, 5)]
    public string passiveEffectDescription;
}
