using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    [Header("Battle References")]
    [SerializeField] private WaveManager waveManager;

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "ForsakenWoods_03";
    [SerializeField] private string nextSpawnPoint = "PlayerSpawnPoint";

    [Header("Battle Settings")]
    [SerializeField] private bool startBattleOnSceneLoad = true;

    private bool battleFinished;

    private void Start()
    {
        if (waveManager == null)
        {
            Debug.LogError("BattleManager: WaveManager belum di-assign!");
            return;
        }

        waveManager.OnAllWavesCompleted += HandleBattleCompleted;

        if (startBattleOnSceneLoad)
            StartBattle();
    }

    public void StartBattle()
    {
        if (waveManager == null)
            return;

        if (waveManager.EncounterStarted)
        {
            Debug.LogWarning("Battle sudah dimulai!");
            return;
        }

        Debug.Log("BATTLE STARTED!");
        waveManager.BeginEncounter();
    }

    private void HandleBattleCompleted()
    {
        if (battleFinished)
            return;

        battleFinished = true;

        Debug.Log("BATTLE COMPLETED! PLAYER VICTORY!");

        Invoke(nameof(LoadNextScene), 3f);
    }

    private void LoadNextScene()
    {
        if (AreaTransitionManager.Instance == null)
        {
            Debug.LogError("AreaTransitionManager tidak ditemukan!");
            return;
        }

        AreaTransitionManager.Instance.TransitionToScene(
            nextSceneName,
            nextSpawnPoint
        );
    }

    private void OnDestroy()
    {
        if (waveManager != null)
            waveManager.OnAllWavesCompleted -= HandleBattleCompleted;
    }
}