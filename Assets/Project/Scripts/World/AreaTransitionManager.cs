using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaTransitionManager : MonoBehaviour
{
    public static AreaTransitionManager Instance { get; private set; }

    [Header("Default Transition Settings")]
    [SerializeField] private string destinationScene = "ForsakenWoods_02";
    [SerializeField] private string spawnPointName = "PlayerSpawnPoint";

    private bool isTransitioning;

    public bool IsTransitioning => isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Kompatibilitas dengan AreaExitTrigger lama.
    public void TransitionToNextArea()
    {
        TransitionToScene(destinationScene, spawnPointName);
    }

    // Sistem transisi fleksibel untuk Story Trigger.
    public void TransitionToScene(
        string targetScene,
        string targetSpawnPoint = "PlayerSpawnPoint")
    {
        if (isTransitioning)
            return;

        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogError("Nama Scene tujuan kosong!");
            return;
        }

        if (PlayerController.Instance == null)
        {
            Debug.LogError("PlayerController tidak ditemukan!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(targetScene))
        {
            Debug.LogError(
                "Scene tidak tersedia di Build Profiles: " + targetScene
            );
            return;
        }

        StartCoroutine(
            LoadTargetScene(targetScene, targetSpawnPoint)
        );
    }

    private IEnumerator LoadTargetScene(
       string targetScene,
       string targetSpawnPoint)
    {
        isTransitioning = true;

        PlayerController player = PlayerController.Instance;

        player.SetMovementEnabled(false);

        Debug.Log("Loading Scene: " + targetScene);

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(targetScene);

        if (operation == null)
        {
            Debug.LogError("Gagal memuat Scene: " + targetScene);

            player.SetMovementEnabled(true);
            isTransitioning = false;
            yield break;
        }

        while (!operation.isDone)
            yield return null;

        // Find Spawn Point
        GameObject spawnPoint = GameObject.Find(targetSpawnPoint);
        if (spawnPoint == null)
            spawnPoint = GameObject.Find("PlayerSpawnPoint");
        if (spawnPoint == null)
            spawnPoint = GameObject.Find("PlayerSpawPoint");
        if (spawnPoint == null)
            spawnPoint = GameObject.Find("SpawnPoint_1");

        // Keep the player's current position if this scene has no spawn marker.
        if (spawnPoint != null)
            player.transform.position = spawnPoint.transform.position;
        else
            Debug.LogWarning("Spawn marker not found; keeping the previous player position.");

        // Reset Rigidbody
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // Save Last Visited Area
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetLastVisitedArea(targetScene);
        }
        else
        {
            Debug.LogError("SaveManager tidak ditemukan!");
        }

        player.SetMovementEnabled(true);

        Debug.Log("SCENE TRANSITION SUCCESSFUL!");
        Debug.Log("Destination: " + targetScene);
        Debug.Log("Spawn Point: " + targetSpawnPoint);

        isTransitioning = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
