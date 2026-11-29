
using UnityEngine;

public class EquipmentUIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private ItemUsageSystem itemUsageSystem;
    [SerializeField] private EquipmentSlotUI[] equipmentSlots;

    private void OnEnable()
    {
        if (equipmentManager != null)
            equipmentManager.OnEquipmentChanged += RefreshAllSlots;
    }

    private void Start()
    {
        if (equipmentManager == null)
        {
            Debug.LogError("EquipmentManager belum dipasang!");
            return;
        }

        foreach (EquipmentSlotUI slot in equipmentSlots)
        {
            if (slot != null)
            {
                slot.Initialize(equipmentManager, itemUsageSystem);
            }
        }
        RefreshAllSlots();
    }

    private void OnDisable()
    {
        if (equipmentManager != null)
            equipmentManager.OnEquipmentChanged -= RefreshAllSlots;
    }

    private void RefreshAllSlots()
    {
        foreach (EquipmentSlotUI slot in equipmentSlots)
        {
            if (slot != null)
                slot.RefreshSlot();
        }
    }
}
