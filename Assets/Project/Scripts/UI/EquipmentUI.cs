
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private GameObject equipmentPanel;
    [SerializeField] private Button closeButton;

    [Header("Equipment Slot Buttons")]
    [SerializeField] private Button weaponSlot;
    [SerializeField] private Button helmetSlot;
    [SerializeField] private Button armorSlot;
    [SerializeField] private Button bootsSlot;
    [SerializeField] private Button accessorySlot;

    [Header("Slot Icons")]
    [SerializeField] private Image weaponIcon;
    [SerializeField] private Image helmetIcon;
    [SerializeField] private Image armorIcon;
    [SerializeField] private Image bootsIcon;
    [SerializeField] private Image accessoryIcon;

    [Header("Equipment Details")]
    [SerializeField] private TMP_Text detailTitle;
    [SerializeField] private TMP_Text detailDescription;
    [SerializeField] private TMP_Text detailStats;

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(CloseEquipmentUI);

        weaponSlot?.onClick.AddListener(
            () => DisplayEquipmentDetails(EquipmentType.Weapon));

        helmetSlot?.onClick.AddListener(
            () => DisplayEquipmentDetails(EquipmentType.Helmet));

        armorSlot?.onClick.AddListener(
            () => DisplayEquipmentDetails(EquipmentType.Armor));

        bootsSlot?.onClick.AddListener(
            () => DisplayEquipmentDetails(EquipmentType.Boots));

        accessorySlot?.onClick.AddListener(
            () => DisplayEquipmentDetails(EquipmentType.Accessory));

        RefreshEquipmentUI();
        ShowDefaultDetails();

        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            ToggleEquipmentUI();
    }

    public void ToggleEquipmentUI()
    {
        if (equipmentPanel == null)
            return;

        if (equipmentPanel.activeSelf)
            CloseEquipmentUI();
        else
            OpenEquipmentUI();
    }

    public void OpenEquipmentUI()
    {
        if (equipmentPanel == null)
            return;

        equipmentPanel.SetActive(true);
        RefreshEquipmentUI();
    }

    public void CloseEquipmentUI()
    {
        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);
    }

    public void RefreshEquipmentUI()
    {
        UpdateSlot(EquipmentType.Weapon, weaponIcon);
        UpdateSlot(EquipmentType.Helmet, helmetIcon);
        UpdateSlot(EquipmentType.Armor, armorIcon);
        UpdateSlot(EquipmentType.Boots, bootsIcon);
        UpdateSlot(EquipmentType.Accessory, accessoryIcon);
    }

    private void UpdateSlot(EquipmentType type, Image icon)
    {
        if (icon == null || equipmentManager == null)
            return;

        EquipmentData item =
            equipmentManager.GetEquippedItem(type);

        if (item != null && item.icon != null)
        {
            icon.sprite = item.icon;
            icon.enabled = true;
        }
        else
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }

    private void DisplayEquipmentDetails(EquipmentType type)
    {
        if (equipmentManager == null)
            return;

        EquipmentData item =
            equipmentManager.GetEquippedItem(type);

        if (item == null)
        {
            if (detailTitle != null)
                detailTitle.text = "Empty Slot";

            if (detailDescription != null)
                detailDescription.text =
                    "No equipment is currently equipped.";

            if (detailStats != null)
                detailStats.text = "";

            return;
        }

        if (detailTitle != null)
            detailTitle.text = item.equipmentName;

        if (detailDescription != null)
            detailDescription.text = item.description;

        if (detailStats != null)
        {
            detailStats.text =
                "HP: +" + item.bonusHealth +
                "\nAttack: +" + item.bonusAttackDamage +
                "\nMagic: +" + item.bonusMagicDamage +
                "\nDefense: +" + item.bonusDefense +
                "\nMovement Speed: +" + item.bonusMovementSpeed;
        }
    }

    private void ShowDefaultDetails()
    {
        if (detailTitle != null)
            detailTitle.text = "Equipment Details";

        if (detailDescription != null)
            detailDescription.text =
                "Select an equipment slot to view details.";

        if (detailStats != null)
            detailStats.text = "No equipment selected.";
    }
}
