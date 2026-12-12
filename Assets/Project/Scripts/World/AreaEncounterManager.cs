
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaEncounterManager : MonoBehaviour
{
    [Header("Dialogue Requirements")]
    [SerializeField] private List<DialogueData> requiredDialogues =
        new List<DialogueData>();

    [Header("System References")]
    [SerializeField] private StoryManager storyManager;
    [SerializeField] private WaveManager waveManager;

    [Header("Barrier Reference")]
    [SerializeField] private BarrierController barrierController;

    private DialogueManager dialogueManager;
    private bool encounterTriggered;

    private void Start()
    {
        dialogueManager = DialogueManager.Instance;

        if (storyManager == null)
        {
            Debug.LogError("StoryManager belum di-assign!");
            return;
        }

        if (waveManager == null)
        {
            Debug.LogError("WaveManager belum di-assign!");
            return;
        }

        if (barrierController == null)
        {
            Debug.LogError("BarrierController belum di-assign!");
            return;
        }

        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager tidak ditemukan!");
            return;
        }

        dialogueManager.OnDialogueEnded += HandleDialogueEnded;
        waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;

        Debug.Log("AreaEncounterManager initialized.");

        StartCoroutine(CheckDialogueProgress());
    }

    private void OnDestroy()
    {
        if (dialogueManager != null)
            dialogueManager.OnDialogueEnded -= HandleDialogueEnded;

        if (waveManager != null)
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
    }

    private void HandleDialogueEnded(DialogueData dialogue)
    {
        if (dialogue == null)
            return;

        if (requiredDialogues.Contains(dialogue))
        {
            StartCoroutine(CheckDialogueProgress());
        }
    }

    private IEnumerator CheckDialogueProgress()
    {
        yield return null;

        if (encounterTriggered)
            yield break;

        if (!AreAllDialoguesCompleted())
            yield break;

        StartEncounter();
    }

    private bool AreAllDialoguesCompleted()
    {
        if (requiredDialogues == null ||
            requiredDialogues.Count == 0)
            return false;

        foreach (DialogueData dialogue in requiredDialogues)
        {
            if (dialogue == null)
            {
                Debug.LogError("Ada Dialogue Data yang kosong!");
                return false;
            }

            if (!storyManager.IsDialogueCompleted(dialogue.dialogueID))
                return false;
        }

        return true;
    }

    private void StartEncounter()
    {
        if (encounterTriggered)
            return;

        encounterTriggered = true;

        Debug.Log("ALL LIEM DIALOGUES COMPLETED!");
        Debug.Log("STARTING AREA ENCOUNTER!");

        waveManager.BeginEncounter();
    }

    private void HandleAllWavesCompleted()
    {
        Debug.Log("All waves completed. Opening barrier...");

        if (barrierController != null)
        {
            barrierController.OpenBarrier();
        }
    }
}
