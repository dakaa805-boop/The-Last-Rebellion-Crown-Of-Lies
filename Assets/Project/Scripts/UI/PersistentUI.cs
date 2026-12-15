
using UnityEngine;
using System.Collections.Generic;

public class PersistentUI : MonoBehaviour
{
    public static PersistentUI Instance { get; private set; }

    private static readonly Dictionary<string, PersistentUI> Instances =
        new Dictionary<string, PersistentUI>();

    [SerializeField] private string persistentKey = "default";

    public string PersistentKey => persistentKey;

    public static bool HasInstance(string key)
    {
        return !string.IsNullOrEmpty(key) &&
               Instances.TryGetValue(key, out PersistentUI value) &&
               value != null;
    }

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(persistentKey))
            persistentKey = gameObject.name;

        if (Instances.TryGetValue(persistentKey, out PersistentUI existing) &&
            existing != null && existing != this)
        {
            Destroy(gameObject);
            return;
        }

        Instances[persistentKey] = this;
        if (Instance == null)
            Instance = this;

        DontDestroyOnLoad(gameObject);

        Debug.Log("Persistent UI initialized: " + persistentKey);
    }

    private void OnDestroy()
    {
        if (Instances.TryGetValue(persistentKey, out PersistentUI registered) &&
            registered == this)
            Instances.Remove(persistentKey);

        if (Instance == this)
        {
            Instance = null;
            foreach (KeyValuePair<string, PersistentUI> entry in Instances)
            {
                if (entry.Value != null)
                {
                    Instance = entry.Value;
                    break;
                }
            }
        }
    }
}
