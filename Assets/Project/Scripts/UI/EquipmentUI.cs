
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private GameObject equipmentPanel;
    [SerializeField] private Button closeButton;

    [Header("Inventory Integration")]
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private InventorySystem inventorySystem;

    private ItemData selectedItem;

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

    [Header("Action Buttons")]
    [SerializeField] private Button equipButton;
    [SerializeField] private Button unequipButton;

    private EquipmentType selectedEquipmentType;

    private void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(CloseEquipmentUI);

        if (inventoryUI != null)
        {
            inventoryUI.OnEquipmentSelected += HandleEquipmentSelected;
            Debug.Log("EquipmentUI subscribed to InventoryUI event!");
        }
        else
        {
            Debug.LogError("InventoryUI reference is missing!");
        }
        if (equipButton != null)
            equipButton.onClick.AddListener(EquipSelectedItem);

        if (unequipButton != null)
            unequipButton.onClick.AddListener(UnequipSelectedItem);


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

        UpdateActionButtons(false, false);
    }

    private void OnDestroy()
    {
        if (inventoryUI != null)
            inventoryUI.OnEquipmentSelected -= HandleEquipmentSelected;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            ToggleEquipmentUI();
    }

    public void ToggleEquipmentUI()
    {
        if (equipmentPanel == null) return;

        if (equipmentPanel.activeSelf)
            CloseEquipmentUI();
        else
            OpenEquipmentUI();
    }

    public void OpenEquipmentUI()
    {
        if (equipmentPanel == null) return;

        equipmentPanel.SetActive(true);
        RefreshEquipmentUI();
    }

    public void CloseEquipmentUI()
    {
        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);
    }

    private void HandleEquipmentSelected(ItemData item)
    {
        Debug.Log("EQUIPMENT UI RECEIVED: " +
            (item != null ? item.itemName : "NULL"));

        if (item == null || item.equipmentData == null)
        {
            Debug.LogWarning("Selected item has no EquipmentData!");
            return;
        }

        selectedItem = item;

        EquipmentData equipment = item.equipmentData;

        detailTitle.text = equipment.equipmentName;
        detailDescription.text = equipment.description;

        detailStats.text =
            "HP: +" + equipment.bonusHealth +
            "\nAttack: +" + equipment.bonusAttackDamage +
            "\nMagic: +" + equipment.bonusMagicDamage +
            "\nDefense: +" + equipment.bonusDefense +
            "\nMovement Speed: +" + equipment.bonusMovementSpeed;

        selectedEquipmentType = item.equipmentData.equipmentType;
        UpdateActionButtons(true, false);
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

        EquipmentData item = equipmentManager.GetEquippedItem(type);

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
        if (equipmentManager == null) return;

        EquipmentData item = equipmentManager.GetEquippedItem(type);

        if (item == null)
        {
            if (detailTitle != null)
                detailTitle.text = "Empty Slot";

            if (detailDescription != null)
                detailDescription.text = "No equipment is currently equipped.";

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

        selectedEquipmentType = type;


        UpdateActionButtons(
            selectedItem != null,
            selectedItem == null && item != null
        );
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

    private void EquipSelectedItem()
    {
        Debug.Log("EQUIP BUTTON CLICKED!");

        if (selectedItem == null)
        {
            Debug.LogError("No equipment selected!");
            return;
        }

        if (equipmentManager == null)
        {
            Debug.LogError("EquipmentManager reference is missing!");
            return;
        }

        if (inventorySystem == null)
        {
            Debug.LogError("InventorySystem reference is missing!");
            return;
        }

        Debug.Log("Attempting to equip: " + selectedItem.itemName);

        bool success = equipmentManager.EquipFromInventory(
            selectedItem,
            inventorySystem
        );

        if (success)
        {
            Debug.Log("EQUIP SUCCESSFUL!");

            selectedItem = null;

            RefreshEquipmentUI();

            if (inventoryUI != null)
                inventoryUI.RefreshInventory();

            ShowDefaultDetails();
            UpdateActionButtons(false, false);
        }
        else
        {
            Debug.LogError("EQUIP FAILED! Check EquipmentManager logs.");
        }
    }

    private void UnequipSelectedItem()
    {
        if (equipmentManager == null || inventorySystem == null)
            return;

        bool success = equipmentManager.UnequipToInventory(
            selectedEquipmentType,
            inventorySystem
        );

        if (success)
        {
            RefreshEquipmentUI();

            if (inventoryUI != null)
                inventoryUI.RefreshInventory();

            ShowDefaultDetails();
            UpdateActionButtons(false, false);
        }
    }

    private void UpdateActionButtons(bool showEquip, bool showUnequip)
    {
        if (equipButton != null)
            equipButton.gameObject.SetActive(showEquip);

        if (unequipButton != null)
            unequipButton.gameObject.SetActive(showUnequip);
    }
}
