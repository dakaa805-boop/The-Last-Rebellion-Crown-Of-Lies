
using UnityEngine;
using TMPro;

public class IncursioController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RelicManager relicManager;

    [Header("Activation")]
    [SerializeField] private KeyCode activationKey = KeyCode.I;

    [Header("Incursio Visuals")]
    [SerializeField] private GameObject incursioArmor;
    [SerializeField] private GameObject incursioSword;

    [Header("UI References")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text activationHintText;

    private void Start()
    {
        UpdateIncursioVisuals();
    }

    private void Update()
    {
        if (Input.GetKeyDown(activationKey))
        {
            if (relicManager == null)
            {
                Debug.LogError(
                    "IncursioController: RelicManager is missing!");
                return;
            }

            relicManager.ToggleActiveAbility();

            UpdateIncursioVisuals();
        }

        // Menjaga visual tetap sesuai status,
        // termasuk ketika Incursio dinonaktifkan melalui Unequip.
        UpdateIncursioVisuals();
    }

    private void UpdateIncursioVisuals()
    {
        if (relicManager == null)
            return;

        bool isActive = relicManager.IsActiveAbilityEnabled;

        if (incursioArmor != null)
            incursioArmor.SetActive(isActive);

        if (incursioSword != null)
            incursioSword.SetActive(isActive);
        
        if (statusText != null)
        {
            statusText.text = isActive
                ? "INCURSIO ACTIVATED"
                : "INCURSIO DEACTIVATED";

            statusText.color = isActive
                ? Color.green
                : Color.gray;
        }

        if (activationHintText != null)
        {
            activationHintText.text = isActive
                ? "Press I to deactivate"
                : "Press I to activate";
        }
    }
}
