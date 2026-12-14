
using UnityEngine;

public class GameBootstrapper : MonoBehaviour
{
    private static GameBootstrapper instance;

    [Header("Core Managers")]
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private StoryManager storyManager;
    [SerializeField] private QuestManager questManager;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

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

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
