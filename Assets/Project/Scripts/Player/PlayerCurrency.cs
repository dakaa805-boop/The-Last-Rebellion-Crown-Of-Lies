
using UnityEngine;
using TMPro;
using System;

public class PlayerCurrency : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private int startingGold = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text goldText;

    private int currentGold;

    public int CurrentGold => currentGold;
    public event Action<int> OnGoldChanged;

    private void Start()
    {
        if (SaveManager.Instance != null &&
            SaveManager.Instance.Data != null &&
            SaveManager.Instance.Data.hasGoldData)
        {
            currentGold = SaveManager.Instance.Data.gold;
        }
        else
        {
            currentGold = startingGold;
        }

        if (SaveManager.Instance != null)
            SaveManager.Instance.SetGold(currentGold, false);

        UpdateGoldUI();

        Debug.Log("Player Gold Initialized: " + currentGold);
    }

    public void AddGold(int amount, bool saveImmediately = true)
    {
        if (amount <= 0)
            return;

        currentGold += amount;

        UpdateGoldUI();

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetGold(
                currentGold,
                saveImmediately
            );
        }

        Debug.Log("Gold received: +" + amount);
        Debug.Log("Current Gold: " + currentGold);
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentGold < amount)
        {
            Debug.LogWarning("Not enough Gold!");
            return false;
        }

        currentGold -= amount;

        UpdateGoldUI();

        if (SaveManager.Instance != null)
            SaveManager.Instance.SetGold(currentGold);

        Debug.Log("Gold spent: -" + amount);
        Debug.Log("Current Gold: " + currentGold);

        return true;
    }

    public int GetGold()
    {
        return currentGold;
    }

    public void ApplySavedGold(int amount)
    {
        currentGold = Mathf.Max(0, amount);
        UpdateGoldUI();
    }

    public void ResetForNewGame()
    {
        currentGold = Mathf.Max(0, startingGold);
        UpdateGoldUI();
    }

    private void UpdateGoldUI()
    {
        if (goldText != null)
            goldText.text = "GOLD: " + currentGold;

        OnGoldChanged?.Invoke(currentGold);
    }
}
