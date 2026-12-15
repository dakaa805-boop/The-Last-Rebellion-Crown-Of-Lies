using UnityEngine;
using System.Collections;
using TMPro;
using System;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Wave Settings")]
    [SerializeField] private float delayBetweenWaves = 3f;
    [SerializeField] private bool endlessMode = false;
    [SerializeField] private int totalWaves = 3;

    [Header("Enemy Scaling")]
    [SerializeField] private int baseEnemyCount = 3;
    [SerializeField] private int baseEnemyHealth = 30;
    [SerializeField] private int baseEnemyDamage = 10;

    [SerializeField] private int healthIncreasePerWave = 5;
    [SerializeField] private int damageIncreasePerWave = 1;
    [SerializeField] private int enemiesIncreasePerWave = 1;

    [Header("UI")]
    [SerializeField] private TMP_Text waveText;

    private int currentWave;
    private bool encounterStarted;
    private bool encounterCompleted;

    public bool EncounterCompleted => encounterCompleted;
    public int CurrentWave => currentWave;
    public bool EncounterStarted => encounterStarted;

    public event Action OnAllWavesCompleted;

    public void BeginEncounter()
    {
        if (encounterStarted)
            return;

        if (enemySpawner == null)
        {
            Debug.LogError("EnemySpawner belum di-assign!");
            return;
        }

        encounterStarted = true;
        currentWave = 0;

        StartCoroutine(StartEndlessWaves());
    }

    private IEnumerator StartEndlessWaves()
    {
        while (endlessMode || currentWave < totalWaves)
        {
            currentWave++;

            // Enemy Scaling
            int enemyCount = baseEnemyCount +
                (currentWave - 1) * enemiesIncreasePerWave;

            int enemyHealth = baseEnemyHealth +
                (currentWave - 1) * healthIncreasePerWave;

            int enemyDamage = baseEnemyDamage +
                (currentWave - 1) * damageIncreasePerWave;

            enemyCount = Mathf.Max(1, enemyCount);
            enemyHealth = Mathf.Max(1, enemyHealth);
            enemyDamage = Mathf.Max(1, enemyDamage);

            // Update UI
            if (waveText != null)
                waveText.text = "WAVE " + currentWave;

            Debug.Log("WAVE " + currentWave + " DIMULAI!");

            // Spawn Enemy
            enemySpawner.SpawnWave(
                enemyCount,
                enemyHealth,
                enemyDamage
            );

            // Wait until all enemies are defeated
            while (enemySpawner.AliveEnemyCount > 0)
            {
                yield return new WaitForSeconds(0.5f);
            }

            // Save Highest Completed Wave
            if (SaveManager.Instance == null)
            {
                Debug.LogError("SaveManager Instance NULL!");
            }
            else if (SaveManager.Instance.Data == null)
            {
                Debug.LogError("SaveData NULL!");
            }
            else
            {
                if (SaveManager.Instance.Data.endlessTrialProgress == null)
                {
                    SaveManager.Instance.Data.endlessTrialProgress =
                        new EndlessTrialProgress();
                }

                var progress =
                    SaveManager.Instance.Data.endlessTrialProgress;

                if (currentWave > progress.highestWave)
                {
                    progress.highestWave = currentWave;

                    SaveManager.Instance.SaveGame(false);

                    Debug.Log("Highest Wave Saved: " + progress.highestWave);
                }
            }

            Debug.Log("WAVE " + currentWave + " SELESAI!");

            if (waveText != null)
                waveText.text = "WAVE " + currentWave + " COMPLETED!";

            yield return new WaitForSeconds(delayBetweenWaves);
        }

        // Normal Battle Completion
        if (!endlessMode)
        {
            encounterCompleted = true;

            if (waveText != null)
                waveText.text = "ALL WAVES COMPLETED!";

            Debug.Log("SEMUA WAVE SELESAI!");

            OnAllWavesCompleted?.Invoke();
        }
    }
}