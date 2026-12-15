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

    [Header("Progression")]
    [SerializeField] private string battleID = "BATTLE_001";
    [SerializeField] private string completedAreaID = "ForsakenWoods_Battle_01";
    [SerializeField] private string nextAreaID = "ForsakenWoods_03";

    [Header("Story")]
    [SerializeField] private string completeChapterID = "CHAPTER_01";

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

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.CompleteBattle(battleID);
            SaveManager.Instance.CompleteArea(completedAreaID);
            SaveManager.Instance.UnlockArea(nextAreaID);
        }
        else
        {
            Debug.LogError("SaveManager tidak ditemukan!");
        }

        StoryChapter currentChapter = StoryManager.Instance != null
            ? StoryManager.Instance.CurrentChapter
            : null;
        if (currentChapter != null &&
            currentChapter.chapterID == completeChapterID)
        {
            StoryManager.Instance.CompleteCurrentChapter();
        }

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
