using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RelicTooltipUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject tooltipPanel;

    [Header("Header")]
    [SerializeField] private Image relicIcon;
    [SerializeField] private TMP_Text relicNameText;
    [SerializeField] private TMP_Text rarityText;

    [Header("Description")]
    [SerializeField] private TMP_Text descriptionText;

    [Header("Passive Bonuses")]
    [SerializeField] private TMP_Text passiveBonusText;
    [SerializeField] private TMP_Text passiveEffectText;

    [Header("Active Ability")]
    [SerializeField] private TMP_Text activeAbilityText;
    [SerializeField] private TMP_Text activeBonusText;

    private void Awake()
    {
        HideTooltip();
    }

    public void ShowTooltip(ItemData item)
    {
        if (item == null || item.relicData == null)
        {
            HideTooltip();
            return;
        }

        RelicData relic = item.relicData;

        if (tooltipPanel != null)
            tooltipPanel.SetActive(true);

        if (relicIcon != null)
        {
            relicIcon.sprite = relic.icon;
            relicIcon.enabled = relic.icon != null;
        }

        if (relicNameText != null)
            relicNameText.text = relic.relicName;

        if (rarityText != null)
            rarityText.text = item.rarity.ToString().ToUpper();

        if (descriptionText != null)
            descriptionText.text = relic.description;

        if (passiveBonusText != null)
            passiveBonusText.text = BuildPassiveBonusText(relic);

        if (passiveEffectText != null)
        {
            passiveEffectText.text =
                string.IsNullOrWhiteSpace(relic.passiveEffectDescription)
                ? "No unique passive effect."
                : relic.passiveEffectDescription;
        }

        if (activeAbilityText != null)
        {
            activeAbilityText.text = relic.hasActiveAbility
                ? "Active Ability Available"
                : "No Active Ability";
        }

        if (activeBonusText != null)
        {
            activeBonusText.text = relic.hasActiveAbility
                ? BuildActiveBonusText(relic)
                : "No active stat bonuses.";
        }
    }

    private string BuildPassiveBonusText(RelicData relic)
    {
        StringBuilder text = new StringBuilder();

        AddStat(text, "HP", relic.bonusHealth);
        AddStat(text, "Attack Damage", relic.bonusAttackDamage);
        AddStat(text, "Magic Damage", relic.bonusMagicDamage);
        AddStat(text, "Defense", relic.bonusDefense);
        AddStat(text, "Movement Speed", relic.bonusMovementSpeed);

        return text.Length > 0
            ? text.ToString()
            : "No passive stat bonuses.";
    }

    private string BuildActiveBonusText(RelicData relic)
    {
        StringBuilder text = new StringBuilder();

        AddStat(text, "HP", relic.activeBonusHealth);
        AddStat(text, "Attack Damage", relic.activeBonusAttackDamage);
        AddStat(text, "Magic Damage", relic.activeBonusMagicDamage);
        AddStat(text, "Defense", relic.activeBonusDefense);
        AddStat(text, "Movement Speed", relic.activeBonusMovementSpeed);

        return text.Length > 0
            ? text.ToString()
            : "No active stat bonuses.";
    }

    private void AddStat(
        StringBuilder text,
        string statName,
        float value)
    {
        if (Mathf.Approximately(value, 0f))
            return;

        string sign = value > 0 ? "+" : "";

        text.AppendLine($"{statName}: {sign}{value:0.##}");
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }
}