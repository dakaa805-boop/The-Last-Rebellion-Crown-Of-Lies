using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private int infusionBonusDamage = 10;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CharacterStats characterStats;

    private float nextAttackTime;
    private bool isInfused;

    // Dipanggil oleh PlayerMagic
    public void SetArcaneInfusion(bool active)
    {
        isInfused = active;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            Attack();
        }
    }

    private void Awake()
    {
        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
            characterStats = GetComponentInParent<CharacterStats>();
    }

    private void Attack()
    {
        if (Time.time < nextAttackTime)
            return;

        if (playerController == null)
            return;

        nextAttackTime = Time.time + attackCooldown;

        float safeAttackRange = Mathf.Max(0.1f, attackRange);
        float hitRadius = safeAttackRange * 0.5f;
        Vector2 attackPosition =
            (Vector2)transform.position +
            playerController.FacingDirection * hitRadius;

        Collider2D[] hitEnemies =
            Physics2D.OverlapCircleAll(attackPosition, hitRadius);


        int totalDamage = characterStats != null
            ? characterStats.AttackDamage
            : attackDamage;

        if (isInfused)
        {
            totalDamage += infusionBonusDamage;
        }

        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable target =
                enemy.GetComponent<IDamageable>();

            if (target == null)
            {
                target = enemy.GetComponentInParent<IDamageable>();
            }

            if (target != null && damagedTargets.Add(target))
            {
                target.TakeDamage(totalDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (playerController == null)
            return;

        float safeAttackRange = Mathf.Max(0.1f, attackRange);
        float hitRadius = safeAttackRange * 0.5f;
        Vector2 attackPosition =
            (Vector2)transform.position +
            playerController.FacingDirection * hitRadius;

        Gizmos.color = isInfused ? Color.cyan : Color.red;
        Gizmos.DrawWireSphere(attackPosition, hitRadius);

    }
}
