using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 30;

    [Header("Boss Settings")]
    [SerializeField] private bool isBoss = false;
    [SerializeField] private BossHealthBar bossHealthBar;
    
    [Header("Quest Settings")]
    [SerializeField] private string questTargetID = "";

    private int currentHealth;
    private DamageFlash damageFlash;
    private SpriteRenderer spriteRenderer;
    private EnemyAI enemyAI;
    private Collider2D enemyCollider;
    private Rigidbody2D rb;

    private bool isDead;

    private GameObject bossVictoryPanel;
    private PlayerCurrency playerCurrency;
    private int bossGoldReward;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (isBoss && bossHealthBar != null)
        {
            bossHealthBar.SetHealth(currentHealth, maxHealth);
        }

        damageFlash = GetComponent<DamageFlash>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyAI = GetComponent<EnemyAI>();
        enemyCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetBossHealthBar(BossHealthBar healthBar)
    {
        if (!isBoss) return;

        bossHealthBar = healthBar;

        if (bossHealthBar != null)
        {
            bossHealthBar.SetBossName(
                gameObject.name.Replace("(Clone)", "").Trim()
        );

        bossHealthBar.SetHealth(currentHealth, maxHealth);
        }
    }

    public void SetBossVictoryPanel(GameObject panel)
    {
        Debug.Log("SetBossVictoryPanel called!");

        if (!isBoss)
        {
            Debug.LogError("This enemy is not marked as Boss!");
            return;
        }

        bossVictoryPanel = panel;

        Debug.Log("Received panel: " +
            (bossVictoryPanel != null ? bossVictoryPanel.name : "NULL"));
    }

    public void SetBossReward(PlayerCurrency currency, int reward)
    {
        if (!isBoss) return;

        playerCurrency = currency;
        bossGoldReward = reward;
    }

    public void ConfigureEndlessTrialHealth(int newMaxHealth)
    {
        if (isBoss) return;

        maxHealth = Mathf.Max(1, newMaxHealth);
        currentHealth = maxHealth;

        Debug.Log("Endless Enemy HP: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (damageFlash != null)
            damageFlash.Flash();

        if (isBoss && bossHealthBar != null)
            bossHealthBar.SetHealth(currentHealth, maxHealth);

        Debug.Log(gameObject.name + " menerima " + damage +
              " damage. HP: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // Enemy Kill Reward
        PlayerController player = PlayerController.Instance;

        if (player != null)
        {
            PlayerCurrency currency =
                player.GetComponent<PlayerCurrency>();

            if (currency != null)
            {
                currency.AddGold(2);
                Debug.Log("Enemy defeated! +2 Gold");
            }
            else
            {
                Debug.LogWarning("PlayerCurrency not found!");
            }
        }
        else
        {
            Debug.LogWarning("PlayerController not found!");
        }

        // Quest Progress
        if (!isBoss && !string.IsNullOrEmpty(questTargetID))
        {
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.AddObjectiveProgress(
                    questTargetID,
                    QuestObjectiveType.KillEnemy,
                    1
                );

                Debug.Log(
                    "Quest Kill Objective Updated: " + questTargetID
                );
            }
        }

        if (isBoss)
        {
            if (bossHealthBar != null)
                bossHealthBar.Hide();

            if (bossVictoryPanel != null)
            {
                bossVictoryPanel.SetActive(true);

                Debug.Log("VICTORY PANEL ACTIVATED!");
            }
            else
            {
                Debug.LogError("BOSS VICTORY PANEL IS NULL!");
            }

            if (bossVictoryPanel != null)
            {
                Transform parent = bossVictoryPanel.transform.parent;

                while (parent != null)
                {
                    Debug.Log(
                        parent.name + " Active: " + parent.gameObject.activeSelf
                    );

                    parent = parent.parent;
                }

                Debug.Log(
                    "Final Active In Hierarchy: " +
                    bossVictoryPanel.activeInHierarchy
                );
            }
        }

        if (playerCurrency != null)
        {
            playerCurrency.AddGold(bossGoldReward);
        }

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (enemyCollider != null)
            enemyCollider.enabled = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(0.3f);

        Destroy(gameObject);
    }
}
