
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


    [Header("Relic System")]
    [SerializeField] private RelicManager relicManager;

    [Header("Relic Slot Buttons")]
    [SerializeField] private Button relicSlot1Button;
    [SerializeField] private Button relicSlot2Button;

    [Header("Relic Slot Icons")]
    [SerializeField] private Image relicSlot1Icon;
    [SerializeField] private Image relicSlot2Icon;

    private ItemData selectedRelic;
    private int selectedRelicSlotIndex = -1;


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

            // Relic Selection Listener
            inventoryUI.OnRelicSelected += HandleRelicSelected;

            Debug.Log("EquipmentUI subscribed to InventoryUI events!");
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
        
        relicSlot1Button?.onClick.AddListener(
            () => SelectRelicSlot(0));

        relicSlot2Button?.onClick.AddListener(
            () => SelectRelicSlot(1));

        RefreshEquipmentUI();
        RefreshRelicUI();
        ShowDefaultDetails();

        if (equipmentPanel != null)
            equipmentPanel.SetActive(false);

        UpdateActionButtons(false, false);
    }

    private void OnDestroy()
    {
        if (inventoryUI != null)
        {
            inventoryUI.OnEquipmentSelected -= HandleEquipmentSelected;
            inventoryUI.OnRelicSelected -= HandleRelicSelected;
        }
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
        RefreshRelicUI();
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

        selectedRelic = null;
        selectedRelicSlotIndex = -1;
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

    private void RefreshRelicUI()
    {
        if (relicManager == null)
        {
            Debug.LogWarning("RelicManager reference is missing!");
            return;
        }

        UpdateRelicSlot(0, relicSlot1Icon);
        UpdateRelicSlot(1, relicSlot2Icon);
    }

    private void UpdateRelicSlot(int slotIndex, Image icon)
    {
        if (icon == null || relicManager == null)
            return;

        ItemData relic = relicManager.GetEquippedRelic(slotIndex);

        if (relic != null && relic.icon != null)
        {
            icon.sprite = relic.icon;
            icon.enabled = true;
        }
        else
        {
            icon.sprite = null;
            icon.enabled = false;
        }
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

        // Reset pilihan sebelumnya.
        selectedItem = null;
        selectedRelic = null;
        selectedRelicSlotIndex = -1;

        EquipmentData item = equipmentManager.GetEquippedItem(type);

        selectedEquipmentType = type;

        if (item == null)
        {
            if (detailTitle != null)
                detailTitle.text = "Empty Slot";

            if (detailDescription != null)
                detailDescription.text = "No equipment is currently equipped.";

            if (detailStats != null)
                detailStats.text = "";

            UpdateActionButtons(false, false);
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

        UpdateActionButtons(false, true);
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
        // Handle Relic equipment first.
    if (selectedRelic != null)
    {
        if (relicManager == null || inventorySystem == null)
            return;

        if (selectedRelicSlotIndex < 0)
        {
            Debug.LogWarning(
                "Pilih Relic Slot terlebih dahulu!"
            );
            return;
        }

        bool relicSuccess = relicManager.EquipFromInventory(
            selectedRelic,
            selectedRelicSlotIndex,
            inventorySystem
        );

        if (relicSuccess)
        {
            Debug.Log("RELIC EQUIPPED SUCCESSFULLY!");

            selectedRelic = null;
            selectedRelicSlotIndex = -1;

            RefreshRelicUI();
            RefreshEquipmentUI();
            inventoryUI?.RefreshInventory();

            ShowDefaultDetails();
            UpdateActionButtons(false, false);
        }

        return;
    }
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
        // Prioritaskan Unequip Relic.
        if (selectedRelicSlotIndex >= 0)
        {
            if (relicManager == null || inventorySystem == null)
                return;

            bool relicSuccess = relicManager.UnequipToInventory(
                selectedRelicSlotIndex,
                inventorySystem
            );

            if (relicSuccess)
            {
                Debug.Log("RELIC UNEQUIPPED SUCCESSFULLY!");

                selectedRelicSlotIndex = -1;
                selectedRelic = null;

                RefreshRelicUI();
                inventoryUI?.RefreshInventory();

                ShowDefaultDetails();
                UpdateActionButtons(false, false);
            }

            return;
        }

        // Unequip Equipment biasa.
        if (equipmentManager == null || inventorySystem == null)
            return;

        bool success = equipmentManager.UnequipToInventory(
            selectedEquipmentType,
            inventorySystem
        );

        if (success)
        {
            RefreshEquipmentUI();
            inventoryUI?.RefreshInventory();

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
    
    private void HandleRelicSelected(ItemData item)
    {
        if (item == null || item.relicData == null)
        {
            Debug.LogWarning("Invalid Relic selected!");
            return;
        }

        selectedItem = null;
        selectedRelic = item;
        selectedRelicSlotIndex = -1;

        RelicData relic = item.relicData;

        detailTitle.text = relic.relicName;
        detailDescription.text = relic.description;

        detailStats.text =
            "HP: +" + relic.bonusHealth +
            "\nAttack: +" + relic.bonusAttackDamage +
            "\nMagic: +" + relic.bonusMagicDamage +
            "\nDefense: +" + relic.bonusDefense +
            "\nMovement Speed: +" + relic.bonusMovementSpeed +
            "\n\nSpecial Ability:\n" +
            relic.passiveEffectDescription;

        UpdateActionButtons(false, false);

        Debug.Log("Selected Relic: " + relic.relicName);
    }

    private void SelectRelicSlot(int slotIndex)
    {
        if (relicManager == null)
        {
            Debug.LogError("RelicManager reference is missing!");
            return;
        }

        selectedItem = null;
        selectedRelicSlotIndex = slotIndex;

        ItemData equippedRelic =
            relicManager.GetEquippedRelic(slotIndex);

        if (equippedRelic != null)
        {
            selectedRelic = null;

            RelicData relic = equippedRelic.relicData;

            detailTitle.text = relic.relicName;
            detailDescription.text = relic.description;

            detailStats.text =
                "HP: +" + relic.bonusHealth +
                "\nAttack: +" + relic.bonusAttackDamage +
                "\nMagic: +" + relic.bonusMagicDamage +
                "\nDefense: +" + relic.bonusDefense +
                "\nMovement Speed: +" + relic.bonusMovementSpeed +
                "\n\nSpecial Ability:\n" +
                relic.passiveEffectDescription;

            UpdateActionButtons(false, true);
        }
        else if (selectedRelic != null)
        {
            RelicData relic = selectedRelic.relicData;

            detailTitle.text = relic.relicName;
            detailDescription.text = relic.description;

            detailStats.text =
                "HP: +" + relic.bonusHealth +
                "\nAttack: +" + relic.bonusAttackDamage +
                "\nMagic: +" + relic.bonusMagicDamage +
                "\nDefense: +" + relic.bonusDefense +
                "\nMovement Speed: +" + relic.bonusMovementSpeed +
                "\n\nSpecial Ability:\n" +
                relic.passiveEffectDescription;

            UpdateActionButtons(true, false);
        }
        else
        {
            detailTitle.text = "Empty Relic Slot";
            detailDescription.text =
                "Select a relic from your inventory to equip it.";

            detailStats.text = "";

            UpdateActionButtons(false, false);
        }
    }

}
