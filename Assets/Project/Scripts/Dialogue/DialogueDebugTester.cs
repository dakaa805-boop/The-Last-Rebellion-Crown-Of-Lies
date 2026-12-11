
using UnityEngine;

public class DialogueDebugTester : MonoBehaviour
{
    [Header("Dialogue Test")]
    [SerializeField] private DialogueData testDialogue;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (DialogueManager.Instance == null)
            {
                Debug.LogError("DialogueManager not found!");
                return;
            }

            if (testDialogue == null)
            {
                Debug.LogError("Test Dialogue is not assigned!");
                return;
            }

            DialogueManager.Instance.StartDialogue(testDialogue);
        }
    }
}
