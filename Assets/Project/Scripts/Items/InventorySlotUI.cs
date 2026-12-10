
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventorySlotUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private Button slotButton;
    [SerializeField] private Image selectionHighlight;

    private ItemData currentItem;
    public bool HasItem => currentItem != null;
    private ItemUsageSystem itemUsage;
    private int currentQuantity;
    public event Action<ItemData> OnEquipmentSelected;
    public event Action<ItemData> OnRelicSelected;
    public event Action<InventorySlotUI> OnSlotSelected;

    [Header("Tooltip")]
    [SerializeField] private RelicTooltipUI relicTooltipUI;
    public void SetRelicTooltip(RelicTooltipUI tooltip)
    {
        relicTooltipUI = tooltip;
    }
    [SerializeField] private ItemTooltipUI tooltipUI;
    public void SetTooltip(ItemTooltipUI tooltip)
    {
        tooltipUI = tooltip;
    }



    private void Awake()
    {
        if (slotButton != null)
        {
            slotButton.onClick.AddListener(OnSlotClicked);
        }

        if (selectionHighlight != null)
        {
        selectionHighlight.enabled = false;
        }
    }

    public void UpdateSlot(
        InventorySlot slot,
        ItemUsageSystem usageSystem)
    {
        itemUsage = usageSystem;

        if (slot == null || slot.IsEmpty())
        {
            ClearSlot();
            return;
        }

        currentItem = slot.item;
        currentQuantity = slot.quantity;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = currentItem.icon;
            itemIcon.enabled = currentItem.icon != null;
        }

        if (quantityText != null)
        {
            quantityText.text = slot.quantity.ToString();
            quantityText.enabled = true;
        }
    }



    private void OnSlotClicked()
    {
        if (currentItem == null)
            return;

        OnSlotSelected?.Invoke(this);

        if (currentItem.itemType == ItemType.Equipment)
        {
            OnEquipmentSelected?.Invoke(currentItem);
            return;
        }

        if (currentItem.itemType == ItemType.Relic)
        {
            if (currentItem.relicData == null)
            {
                Debug.LogWarning(
                    "Relic item has no RelicData assigned!"
                );
                return;
            }

            OnRelicSelected?.Invoke(currentItem);
            return;
        }

        UseCurrentItem();
    }


    private void UseCurrentItem()
    {
        if (currentItem == null || itemUsage == null)
            return;

        itemUsage.UseItem(currentItem);
    }

    public void ClearSlot()
    {
        currentItem = null;
        currentQuantity = 0;

        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }

        if (quantityText != null)
        {
            quantityText.text = "";
            quantityText.enabled = false;
        }
        if (selectionHighlight != null)
        {
            selectionHighlight.enabled = false;
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentItem == null)
            return;

        if (currentItem.itemType == ItemType.Relic)
        {
            if (relicTooltipUI != null)
                relicTooltipUI.ShowTooltip(currentItem);

            return;
        }

        if (tooltipUI != null)
            tooltipUI.ShowTooltip(currentItem, currentQuantity);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipUI != null)
            tooltipUI.HideTooltip();

        if (relicTooltipUI != null)
            relicTooltipUI.HideTooltip();
    }

    public void SetSelected(bool selected)
    {
        if (selectionHighlight != null)
            selectionHighlight.enabled = selected;
    }
}
