
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Shop References")]
    [SerializeField] private PlayerCurrency playerCurrency;
    [SerializeField] private Transform itemListContainer;
    [SerializeField] private ShopItemSlot itemSlotPrefab;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private InventorySystem inventory;

    [Header("Shop Items")]
    [SerializeField]
    private List<ItemData> shopItems =
        new List<ItemData>();

    [Header("Shop Controls")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.B;



    private void Start()
    {
        RefreshGoldUI();
        CreateShopItems();

        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleShop();
        }
    }

    private void ToggleShop()
    {
        if (shopPanel == null)
            return;

        shopPanel.SetActive(!shopPanel.activeSelf);
    }

    private void CreateShopItems()
    {
        foreach (ItemData item in shopItems)
        {
            if (item == null)
                continue;

            ShopItemSlot slot = Instantiate(
                itemSlotPrefab,
                itemListContainer
            );

            slot.Setup(item, BuyItem, SellItem);
        }
    }


    private void BuyItem(ItemData item)
    {
        if (item == null || playerCurrency == null || inventory == null)
            return;

        int price = item.buyPrice;

        if (price <= 0)
        {
            Debug.LogWarning("Invalid item price!");
            return;
        }

        if (playerCurrency.GetGold() < price)
        {
            Debug.LogWarning("Not enough Gold!");
            return;
        }

        // Add item first. If inventory is full, Gold stays unchanged.
        bool added = inventory.AddItem(item, 1);

        if (!added)
        {
            Debug.LogWarning("Purchase failed: Inventory is full!");
            return;
        }

        // Spend Gold only after item was successfully added.
        bool spent = playerCurrency.SpendGold(price);

        if (!spent)
        {
            // Roll back the item if spending Gold unexpectedly fails.
            inventory.RemoveItem(item, 1);
            Debug.LogError("Purchase failed: Gold transaction rejected!");
            return;
        }

        RefreshGoldUI();

        Debug.Log("Purchase successful: " + item.itemName);
    }

    private void SellItem(ItemData item)
    {
        if (item == null || playerCurrency == null || inventory == null)
            return;

        int price = item.sellPrice;

        if (price <= 0)
        {
            Debug.LogWarning("Invalid sell price!");
            return;
        }

        if (inventory.GetItemCount(item) < 1)
        {
            Debug.LogWarning("You don't have this item!");
            return;
        }

        bool removed = inventory.RemoveItem(item, 1);

        if (!removed)
        {
            Debug.LogWarning("Failed to remove item!");
            return;
        }

        playerCurrency.AddGold(price);
        RefreshGoldUI();

        Debug.Log("Item sold: " + item.itemName + " for " + price + " Gold");
    }

    private void RefreshGoldUI()
    {
        if (goldText != null && playerCurrency != null)
        {
            goldText.text =
                "GOLD: " + playerCurrency.GetGold();
        }
    }
}
