
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentSlotUI : MonoBehaviour
{
    [Header("Slot Settings")]
    [SerializeField] private EquipmentType slotType;

    [Header("UI References")]
    [SerializeField] private TMP_Text slotNameText;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private Image itemIcon;
    [SerializeField] private Button unequipButton;

    private EquipmentManager equipmentManager;
    private ItemUsageSystem itemUsageSystem;

    private void Awake()
    {
        if (unequipButton != null)
        {
            unequipButton.onClick.AddListener(UnequipItem);
        }
    }

    public void Initialize(
        EquipmentManager manager,
        ItemUsageSystem usageSystem)
    {
        equipmentManager = manager;
        itemUsageSystem = usageSystem;

        RefreshSlot();
    }

    public void RefreshSlot()
    {
        if (equipmentManager == null)
            return;

        EquipmentData equipment =
            equipmentManager.GetEquippedItem(slotType);

        if (slotNameText != null)
            slotNameText.text = slotType.ToString().ToUpper();

        if (itemNameText != null)
        {
            itemNameText.text = equipment != null
                ? equipment.equipmentName
                : "Empty";
        }

        if (itemIcon != null)
        {
            itemIcon.sprite = equipment != null
                ? equipment.icon
                : null;

            itemIcon.enabled =
                equipment != null && equipment.icon != null;
        }

        if (unequipButton != null)
        {
            unequipButton.interactable = equipment != null;
        }
    }

    private void UnequipItem()
    {
        if (itemUsageSystem == null)
            return;

        bool success = itemUsageSystem.UnequipEquipment(slotType);

        if (success)
        {
            RefreshSlot();
        }
    }
}
