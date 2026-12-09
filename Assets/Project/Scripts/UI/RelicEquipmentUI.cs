
using UnityEngine;
using UnityEngine.UI;

public class RelicEquipmentUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private RelicManager relicManager;

    [Header("Equip Buttons")]
    [SerializeField] private Button equipSlot1Button;
    [SerializeField] private Button equipSlot2Button;

    [Header("Unequip Buttons")]
    [SerializeField] private Button unequipSlot1Button;
    [SerializeField] private Button unequipSlot2Button;

    private ItemData selectedRelic;

    private void OnEnable()
    {
        if (inventoryUI != null)
            inventoryUI.OnRelicSelected += SelectRelic;
    }

    private void OnDisable()
    {
        if (inventoryUI != null)
            inventoryUI.OnRelicSelected -= SelectRelic;
    }

    private void Start()
    {
        if (equipSlot1Button != null)
            equipSlot1Button.onClick.AddListener(EquipSlot1);

        if (equipSlot2Button != null)
            equipSlot2Button.onClick.AddListener(EquipSlot2);

        if (unequipSlot1Button != null)
            unequipSlot1Button.onClick.AddListener(UnequipSlot1);

        if (unequipSlot2Button != null)
            unequipSlot2Button.onClick.AddListener(UnequipSlot2);
    }

    private void SelectRelic(ItemData item)
    {
        selectedRelic = item;

        Debug.Log("Selected Relic: " + item.itemName);
    }

    private void EquipSlot1()
    {
        EquipRelic(0);
    }

    private void EquipSlot2()
    {
        EquipRelic(1);
    }

    private void EquipRelic(int slotIndex)
    {
        if (selectedRelic == null)
        {
            Debug.LogWarning("Please select a relic first!");
            return;
        }

        if (relicManager.EquipFromInventory(
            selectedRelic, slotIndex, inventory))
        {
            selectedRelic = null;
            Debug.Log("Relic equipped successfully!");
        }
    }

    private void UnequipSlot1()
    {
        relicManager.UnequipToInventory(0, inventory);
    }

    private void UnequipSlot2()
    {
        relicManager.UnequipToInventory(1, inventory);
    }
}
