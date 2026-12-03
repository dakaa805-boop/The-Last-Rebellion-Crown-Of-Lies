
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

    public void RecalculateStats()
    {
        MaxHealth = Mathf.Max(1, baseMaxHealth + bonusHealth);
        AttackDamage = Mathf.Max(0, baseAttackDamage + bonusAttackDamage);
        MagicDamage = Mathf.Max(0, baseMagicDamage + bonusMagicDamage);
        Defense = Mathf.Max(0, baseDefense + bonusDefense);
        MovementSpeed = Mathf.Max(0f, baseMovementSpeed + bonusMovementSpeed);

        Debug.Log("Character Stats Updated!");
    }

    [ContextMenu("Test Equipment Bonus")]
    private void TestEquipmentBonus()
    {
        SetEquipmentBonuses(
            20,  // Health
            10,  // Attack
            10,  // Magic
            5,   // Defense
            0f  // Movement Speed
        );

        Debug.Log(
            $"Max HP: {MaxHealth} | " +
            $"Attack: {AttackDamage} | " +
            $"Magic: {MagicDamage} | " +
            $"Defense: {Defense} | " +
            $"Movement Speed: {MovementSpeed}"
        );
    }
}
