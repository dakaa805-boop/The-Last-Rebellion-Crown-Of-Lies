using UnityEngine;

public class WaveManagerDebugTester : MonoBehaviour
{
    [SerializeField] private WaveManager waveManager;

    [Header("Debug Controls")]
    [SerializeField] private KeyCode startEncounterKey = KeyCode.L;

    private void Update()
    {
        if (Input.GetKeyDown(startEncounterKey))
        {
            StartEncounterDebug();
        }
    }

    private void StartEncounterDebug()
    {
        if (waveManager == null)
        {
            Debug.LogError("WaveManager belum di-assign!");
            return;
        }

        if (waveManager.EncounterStarted)
        {
            Debug.LogWarning("Encounter sudah dimulai!");
            return;
        }

        Debug.Log("DEBUG: FORCE START ENCOUNTER!");

        waveManager.BeginEncounter();
    }
}