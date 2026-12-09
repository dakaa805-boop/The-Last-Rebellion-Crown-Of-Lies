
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

    [Header("Passive Stat Bonuses")]
    public int bonusHealth;
    public int bonusAttackDamage;
    public int bonusMagicDamage;
    public int bonusDefense;
    public float bonusMovementSpeed;

    [Header("Active Ability")]
    public bool hasActiveAbility;

    [TextArea(3, 5)]
    public string passiveEffectDescription;

    [Header("Active Stat Bonuses")]
    public int activeBonusHealth;
    public int activeBonusAttackDamage;
    public int activeBonusMagicDamage;
    public int activeBonusDefense;
    public float activeBonusMovementSpeed;
}
