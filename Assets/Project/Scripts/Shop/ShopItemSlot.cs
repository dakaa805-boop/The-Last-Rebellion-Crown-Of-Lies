
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemSlot : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemPriceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button sellButton;

    private Action<ItemData> onSellClicked;

    private ItemData currentItem;
    private Action<ItemData> onBuyClicked;

    private void Awake()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(BuyItem);
        }

        if (sellButton != null)
            sellButton.onClick.AddListener(SellItem);
    }

    public void Setup(
       ItemData item,
       Action<ItemData> buyCallback,
       Action<ItemData> sellCallback)
    {
        currentItem = item;
        onBuyClicked = buyCallback;
        onSellClicked = sellCallback;

        if (currentItem == null) return;

        if (itemNameText != null)
            itemNameText.text = currentItem.itemName;

        if (itemPriceText != null)
            itemPriceText.text = currentItem.buyPrice + " Gold";

        if (buyButton != null)
            buyButton.interactable = currentItem.buyPrice > 0;

        if (sellButton != null)
            sellButton.interactable = currentItem.sellPrice > 0;
    }

    private void BuyItem()
    {
        if (currentItem == null)
            return;

        onBuyClicked?.Invoke(currentItem);
    }

    private void SellItem()
    {
        if (currentItem == null) return;
        onSellClicked?.Invoke(currentItem);
    }
}
