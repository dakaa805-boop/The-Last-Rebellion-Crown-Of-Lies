
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrapper : MonoBehaviour
{
    public static GameBootstrapper Instance { get; private set; }

    [Header("Core Managers")]
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private StoryManager storyManager;
    [SerializeField] private QuestManager questManager;

    [Header("Persistent UI")]
    [SerializeField] private GameObject persistentGameplayUiPrefab;
    private bool isLoadingGameplay;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Unity only preserves root GameObjects. In the menu scene this object
        // is parented under the Canvas, along with the core managers.
        transform.SetParent(null, true);
        KeepManager(saveManager);
        KeepManager(dialogueManager);
        KeepManager(storyManager);
        KeepManager(questManager);

        DontDestroyOnLoad(gameObject);
    }

    private void KeepManager(Component manager)
    {
        if (manager == null || manager.transform == transform)
            return;

        if (!manager.transform.IsChildOf(transform))
            manager.transform.SetParent(transform, true);
    }
    private void Start()
    {
        ValidateManagers();
    }

    private void ValidateManagers()
    {
        bool valid = true;

        if (saveManager == null)
        {
            Debug.LogError("SaveManager is missing!");
            valid = false;
        }

        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager is missing!");
            valid = false;
        }

        if (storyManager == null)
        {
            Debug.LogError("StoryManager is missing!");
            valid = false;
        }

        if (questManager == null)
        {
            Debug.LogError("QuestManager is missing!");
            valid = false;
        }

        if (valid)
        {
            Debug.Log("GameBootstrapper initialized successfully!");
        }
    }

    public void EnsureGameplayUI()
    {
        if (PersistentUI.HasInstance("gameplay-hud"))
            return;

        if (persistentGameplayUiPrefab == null)
        {
            Debug.LogError("Persistent gameplay UI prefab is missing!");
            return;
        }

        Instantiate(persistentGameplayUiPrefab);
    }

    public void BeginNewGame(string sceneName, GameObject playerPrefab, string spawnPointName)
    {
        if (!isLoadingGameplay)
            StartCoroutine(LoadGameplay(sceneName, playerPrefab, spawnPointName, true));
    }

    public void BeginContinueGame(string sceneName, GameObject playerPrefab, string spawnPointName)
    {
        if (!isLoadingGameplay)
            StartCoroutine(LoadGameplay(sceneName, playerPrefab, spawnPointName, false));
    }

    private IEnumerator LoadGameplay(
        string sceneName,
        GameObject playerPrefab,
        string spawnPointName,
        bool newGame)
    {
        isLoadingGameplay = true;
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        if (operation == null)
        {
            Debug.LogError("Gameplay scene could not be loaded: " + sceneName);
            isLoadingGameplay = false;
            yield break;
        }

        while (!operation.isDone)
            yield return null;

        EnsureGameplayUI();
        GameObject spawnPoint = newGame
            ? (string.IsNullOrWhiteSpace(spawnPointName) ? null : GameObject.Find(spawnPointName))
            : FindSpawnPoint(spawnPointName);
        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.transform.position : Vector3.zero;

        PlayerController player = PlayerController.Instance;
        if (player == null && playerPrefab != null)
        {
            GameObject instance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            player = instance.GetComponent<PlayerController>();
        }

        // Wait for Start methods so saved state is applied after default initialization.
        yield return null;

        player = PlayerController.Instance;
        if (player == null)
        {
            Debug.LogError("Player could not be initialized in scene: " + sceneName);
            isLoadingGameplay = false;
            yield break;
        }

        player.transform.position = spawnPosition;
        if (newGame)
        {
            player.ResetForNewGame();
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.Data.areaProgress.lastVisitedArea = sceneName;
                SaveManager.Instance.SaveGame();
            }
        }
        else if (SaveManager.Instance != null)
        {
            SaveManager.Instance.ApplySavedPlayerState();
        }

        player.SetMovementEnabled(true);
        isLoadingGameplay = false;
    }

    private static GameObject FindSpawnPoint(string preferredName)
    {
        GameObject point = string.IsNullOrWhiteSpace(preferredName)
            ? null
            : GameObject.Find(preferredName);
        if (point == null)
            point = GameObject.Find("PlayerSpawnPoint");
        if (point == null)
            point = GameObject.Find("PlayerSpawPoint");
        if (point == null)
            point = GameObject.Find("SpawnPoint_1");
        return point;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
