
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] private int baseMaxHealth = 100;
    [SerializeField] private int baseAttackDamage = 10;
    [SerializeField] private int baseMagicDamage = 10;
    [SerializeField] private int baseDefense = 0;
    [SerializeField] private float baseMovementSpeed = 5f;

    [Header("Equipment Bonuses")]
    private int bonusHealth;
    private int bonusAttackDamage;
    private int bonusMagicDamage;
    private int bonusDefense;
    private float bonusMovementSpeed;

    [Header("Relic Bonuses")]
    private int relicBonusHealth;
    private int relicBonusAttack;
    private int relicBonusMagic;
    private int relicBonusDefense;
    private float relicBonusMovementSpeed;

    public int MaxHealth { get; private set; }
    public int AttackDamage { get; private set; }
    public int MagicDamage { get; private set; }
    public int MagicDamageBonus => bonusMagicDamage;
    public int Defense { get; private set; }
    public float MovementSpeed { get; private set; }

    private void Awake()
    {
        RecalculateStats();
    }

    public void SetEquipmentBonuses(
        int health,
        int attack,
        int magic,
        int defense,
        float movementSpeed)
    {
        bonusHealth = health;
        bonusAttackDamage = attack;
        bonusMagicDamage = magic;
        bonusDefense = defense;
        bonusMovementSpeed = movementSpeed;

        RecalculateStats();
    }

    public void SetRelicBonuses(
        int health,
        int attack,
        int magic,
        int defense,
        float movementSpeed)
    {
        relicBonusHealth = health;
        relicBonusAttack = attack;
        relicBonusMagic = magic;
        relicBonusDefense = defense;
        relicBonusMovementSpeed = movementSpeed;

        RecalculateStats();
    }

    public void RecalculateStats()
    {
        MaxHealth = Mathf.Max(
            1,
            baseMaxHealth + bonusHealth + relicBonusHealth
        );

        AttackDamage = Mathf.Max(
            0,
            baseAttackDamage + bonusAttackDamage + relicBonusAttack
        );

        MagicDamage = Mathf.Max(
            0,
            baseMagicDamage + bonusMagicDamage + relicBonusMagic
        );

        Defense = Mathf.Max(
            0,
            baseDefense + bonusDefense + relicBonusDefense
        );

        MovementSpeed = Mathf.Max(
            0f,
            baseMovementSpeed + bonusMovementSpeed + relicBonusMovementSpeed
        );

        Debug.Log(
            $"Character Stats Updated | " +
            $"HP: {MaxHealth} | " +
            $"Attack: {AttackDamage} | " +
            $"Magic: {MagicDamage} | " +
            $"Defense: {Defense} | " +
            $"Speed: {MovementSpeed}"
        );
    }
}
