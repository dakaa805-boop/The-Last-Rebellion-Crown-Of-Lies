using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Melee Enemy")]
    [SerializeField] private GameObject meleePrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    private readonly List<GameObject> spawnedEnemies =
        new List<GameObject>();

    public int AliveEnemyCount
    {
        get
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);
            return spawnedEnemies.Count;
        }
    }

    public void SpawnWave(
        int enemyCount,
        int enemyHealth,
        int enemyDamage)
    {
        if (player == null)
        {
            Debug.LogError("Player belum di-assign!");
            return;
        }

        if (meleePrefab == null)
        {
            Debug.LogError("Melee Prefab belum di-assign!");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Spawn Points belum diatur!");
            return;
        }

        spawnedEnemies.Clear();

        for (int i = 0; i < enemyCount; i++)
        {
            Transform spawnPoint =
                spawnPoints[i % spawnPoints.Length];

            GameObject enemy = Instantiate(
                meleePrefab,
                spawnPoint.position,
                Quaternion.identity
            );

            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();

            if (ai != null)
            {
                ai.SetTarget(player);
                ai.ConfigureEndlessTrialDamage(enemyDamage);
            }

            if (health != null)
            {
                health.ConfigureEndlessTrialHealth(enemyHealth);
            }
            else
            {
                Debug.LogError(
                    "Enemy Prefab tidak memiliki EnemyHealth!"
                );
            }

            spawnedEnemies.Add(enemy);
        }

        Debug.Log("Spawned " + enemyCount + " Melee Enemies!");
    }
}