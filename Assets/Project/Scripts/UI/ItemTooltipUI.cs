
using UnityEngine;
using TMPro;

public class ItemTooltipUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text tooltipText;

    [Header("Position Settings")]
    [SerializeField] private Vector2 mouseOffset = new Vector2(15f, -15f);
    [SerializeField] private Vector2 screenPadding = new Vector2(10f, 10f);

    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private Canvas parentCanvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();

        if (parentCanvas != null)
            canvasRect = parentCanvas.GetComponent<RectTransform>();

        HideTooltip();
    }

    private void Update()
    {
        if (gameObject.activeSelf)
            UpdateTooltipPosition();
    }

    public void ShowTooltip(ItemData item, int quantity)
    {
        if (item == null || tooltipText == null)
            return;

        Color rarityColor = GetRarityColor(item.rarity);

        string colorHex = ColorUtility.ToHtmlStringRGB(rarityColor);

        tooltipText.text =
            $"<b><color=#{colorHex}>{item.itemName}</color></b>\n" +
            $"<color=#{colorHex}>{item.rarity}</color>\n\n" +
            $"<color=#FFD700>{item.itemType}</color>\n\n" +
            $"{item.description}\n\n" +
            $"Quantity: {quantity}";

        gameObject.SetActive(true);
        UpdateTooltipPosition();
    }

    private void UpdateTooltipPosition()
    {
        if (parentCanvas == null || canvasRect == null)
            return;

        Camera uiCamera = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : parentCanvas.worldCamera;

        Vector2 mousePosition = Input.mousePosition;
        Vector2 localPoint;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            mousePosition,
            uiCamera,
            out localPoint))
            return;

        Vector2 targetPosition = localPoint + mouseOffset;

        Canvas.ForceUpdateCanvases();

        Vector2 tooltipSize = rectTransform.rect.size;
        Vector2 canvasSize = canvasRect.rect.size;

        Vector2 minPosition = canvasRect.rect.min + screenPadding;
        Vector2 maxPosition = canvasRect.rect.max - screenPadding;

        float pivotX = rectTransform.pivot.x;
        float pivotY = rectTransform.pivot.y;

        float minX = minPosition.x + tooltipSize.x * pivotX;
        float maxX = maxPosition.x - tooltipSize.x * (1f - pivotX);

        float minY = minPosition.y + tooltipSize.y * pivotY;
        float maxY = maxPosition.y - tooltipSize.y * (1f - pivotY);

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        rectTransform.anchoredPosition = targetPosition;
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);
    }

    private Color GetRarityColor(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Common:
                return new Color32(190, 190, 190, 255);

            case ItemRarity.Uncommon:
                return new Color32(80, 200, 100, 255);

            case ItemRarity.Rare:
                return new Color32(70, 140, 255, 255);

            case ItemRarity.Epic:
                return new Color32(180, 90, 230, 255);

            case ItemRarity.Legendary:
                return new Color32(255, 190, 50, 255);

            default:
                return Color.white;
        }
    }
}
