
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaTransitionManager : MonoBehaviour
{
    public static AreaTransitionManager Instance { get; private set; }

    [Header("Transition Settings")]
    [SerializeField] private string destinationScene = "ForsakenWoods_02";
    [SerializeField] private string spawnPointName = "PlayerSpawnPoint";

    private bool isTransitioning;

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

    public void TransitionToNextArea()
    {
        if (isTransitioning)
            return;

        if (PlayerController.Instance == null)
        {
            Debug.LogError("PlayerController tidak ditemukan!");
            return;
        }

        StartCoroutine(LoadNextArea());
    }

    private IEnumerator LoadNextArea()
    {
        isTransitioning = true;

        PlayerController player = PlayerController.Instance;

        player.SetMovementEnabled(false);

        Debug.Log("Loading Area: " + destinationScene);

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(destinationScene);

        if (operation == null)
        {
            Debug.LogError("Gagal memuat Scene: " + destinationScene);
            player.SetMovementEnabled(true);
            isTransitioning = false;
            yield break;
        }

        while (!operation.isDone)
            yield return null;

        GameObject spawnPoint = GameObject.Find(spawnPointName);

        if (spawnPoint == null)
        {
            Debug.LogError("PlayerSpawnPoint tidak ditemukan!");

            player.SetMovementEnabled(true);
            isTransitioning = false;
            yield break;
        }

        player.transform.position = spawnPoint.transform.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        player.SetMovementEnabled(true);

        Debug.Log("AREA TRANSITION SUCCESSFUL!");

        isTransitioning = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
