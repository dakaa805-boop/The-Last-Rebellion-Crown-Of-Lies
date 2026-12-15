
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private int infusionBonusDamage = 10;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("Slash Effect")]
    [SerializeField] private GameObject slashEffectPrefab;
    [SerializeField] private float slashEffectOffset = 0.7f;
    [SerializeField] private float slashEffectLifetime = 0.5f;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CharacterStats characterStats;

    private float nextAttackTime;
    private bool isInfused;

    private void Awake()
    {
        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
            characterStats = GetComponentInParent<CharacterStats>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
            Attack();
    }

    public void SetArcaneInfusion(bool active)
    {
        isInfused = active;
    }

    private void Attack()
    {
        if (Time.time < nextAttackTime)
            return;

        if (playerController == null)
            return;

        nextAttackTime = Time.time + attackCooldown;

        Vector2 direction = playerController.FacingDirection.normalized;

        if (direction == Vector2.zero)
            direction = Vector2.down;

        // Tampilkan efek slash
        SpawnSlashEffect(direction);

        // Hit detection
        float safeAttackRange = Mathf.Max(1f, attackRange);
        float hitRadius = safeAttackRange;

        Vector2 attackPosition =
            (Vector2)transform.position +
            direction * hitRadius;

        Collider2D[] hitEnemies =
            Physics2D.OverlapCircleAll(attackPosition, hitRadius);

        int totalDamage = characterStats != null
            ? characterStats.AttackDamage
            : attackDamage;

        if (isInfused)
            totalDamage += infusionBonusDamage;

        HashSet<IDamageable> damagedTargets =
            new HashSet<IDamageable>();

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable target =
                enemy.GetComponent<IDamageable>();

            if (target == null)
                target = enemy.GetComponentInParent<IDamageable>();

            if (target != null && damagedTargets.Add(target))
                target.TakeDamage(totalDamage);
        }
    }

    
    private void SpawnSlashEffect(Vector2 direction)
    {
        if (slashEffectPrefab == null)
        {
            Debug.LogWarning("Slash Effect Prefab belum diatur!");
            return;
        }

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        // Spawn sebagai child Player
        GameObject effect = Instantiate(
            slashEffectPrefab,
            playerController.transform
        );

        // Atur posisi relatif terhadap Player
        effect.transform.localPosition =
            (Vector3)(direction * slashEffectOffset);

        effect.transform.localRotation =
            Quaternion.Euler(0f, 0f, angle);

        effect.transform.localScale = Vector3.one;

        // Atur sorting agar efek terlihat di depan Player
        SpriteRenderer playerRenderer =
            playerController.GetComponentInChildren<SpriteRenderer>();

        SpriteRenderer effectRenderer =
            effect.GetComponentInChildren<SpriteRenderer>();

        if (playerRenderer != null && effectRenderer != null)
        {
            effectRenderer.sortingLayerID =
                playerRenderer.sortingLayerID;

            effectRenderer.sortingOrder =
                playerRenderer.sortingOrder + 1;
        }

        Destroy(effect, slashEffectLifetime);
    }


    private void OnDrawGizmosSelected()
    {
        if (playerController == null)
            return;

        float safeAttackRange = Mathf.Max(1f, attackRange);

        Vector2 attackPosition =
            (Vector2)transform.position +
            playerController.FacingDirection * safeAttackRange;

        Gizmos.color = isInfused ? Color.cyan : Color.red;
        Gizmos.DrawWireSphere(attackPosition, safeAttackRange);
    }
}
