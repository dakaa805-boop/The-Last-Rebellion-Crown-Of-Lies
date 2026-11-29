
using UnityEngine;

public class EquipmentToggle : MonoBehaviour
{
    [SerializeField] private GameObject equipmentPanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.E;

    private void Start()
    {
        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            ToggleEquipment();
    }

    public void ToggleEquipment()
    {
        if (equipmentPanel != null)
            equipmentPanel.SetActive(!equipmentPanel.activeSelf);
    }

    public void CloseEquipment()
    {
        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);
    }
}
