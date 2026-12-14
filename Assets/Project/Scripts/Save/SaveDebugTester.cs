using UnityEngine;

public class SaveDebugTester : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.DeleteSave();
                Debug.Log("DEBUG: Save berhasil di-reset!");
            }
        }
    }
}