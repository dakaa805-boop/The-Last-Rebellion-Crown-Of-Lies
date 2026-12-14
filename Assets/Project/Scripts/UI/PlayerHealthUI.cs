using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthBar;

    private PlayerHealth playerHealth;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        ConnectPlayerHealth();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ConnectPlayerHealth();
    }

    private void ConnectPlayerHealth()
    {
        if (PlayerController.Instance == null)
        {
            Debug.LogWarning("Player belum ditemukan!");
            return;
        }

        playerHealth = PlayerController.Instance.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth tidak ditemukan pada Player!");
            return;
        }

        playerHealth.healthBar = healthBar;
        playerHealth.SendMessage("UpdateHealthBar", SendMessageOptions.DontRequireReceiver);

        Debug.Log("HealthBar berhasil terhubung ke Player!");
    }
}