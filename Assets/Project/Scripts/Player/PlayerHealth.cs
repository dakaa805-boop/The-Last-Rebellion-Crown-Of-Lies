
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("References")]
    [SerializeField] private CharacterStats characterStats;

    [Header("UI")]
    public Slider healthBar;
    public GameObject gameOverPanel;

    private bool isDead = false;
    private DamageFlash damageFlash;
    private int lastKnownMaxHealth;

    private void Awake()
    {
        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
            Debug.LogError("CharacterStats not found on Player!");

        damageFlash = GetComponent<DamageFlash>();
    }

    private void Start()
    {
        if (characterStats != null)
            maxHealth = characterStats.MaxHealth;

        currentHealth = maxHealth;
        lastKnownMaxHealth = maxHealth;

        UpdateHealthBar();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        SyncMaxHealth();
    }

    private void SyncMaxHealth()
    {
        if (characterStats == null)
            return;

        int newMaxHealth = characterStats.MaxHealth;

        if (newMaxHealth == lastKnownMaxHealth)
            return;

        int difference = newMaxHealth - lastKnownMaxHealth;

        maxHealth = newMaxHealth;
        currentHealth = Mathf.Clamp(
            currentHealth + difference,
            0,
            maxHealth
        );

        lastKnownMaxHealth = newMaxHealth;

        UpdateHealthBar();

        Debug.Log(
            $"Player HP Updated: {currentHealth}/{maxHealth}"
        );
    }


    public void TakeDamage(int damage)
    {
        if (isDead) return;

        int defense = characterStats != null
            ? characterStats.Defense
            : 0;

        int finalDamage = Mathf.Max(1, damage - defense);

        currentHealth -= finalDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (damageFlash != null)
            damageFlash.Flash();

        UpdateHealthBar();

        Debug.Log(
            $"Incoming Damage: {damage} | " +
            $"Defense: {defense} | " +
            $"Final Damage: {finalDamage} | " +
            $"Player HP: {currentHealth}"
        );

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void ApplySavedHealth(int savedHealth)
    {
        if (characterStats != null)
            maxHealth = characterStats.MaxHealth;

        currentHealth = Mathf.Clamp(savedHealth, 1, maxHealth);
        lastKnownMaxHealth = maxHealth;
        isDead = false;
        Time.timeScale = 1f;
        UpdateHealthBar();
    }

    public void ResetForNewGame()
    {
        if (characterStats != null)
            maxHealth = characterStats.MaxHealth;

        currentHealth = maxHealth;
        lastKnownMaxHealth = maxHealth;
        isDead = false;
        Time.timeScale = 1f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        UpdateHealthBar();
    }

    private void Die()
    {
        isDead = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("PLAYER DEFEATED!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
