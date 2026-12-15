
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class RegisterUI : MonoBehaviour
{
    [Header("Input Fields")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private TMP_InputField confirmPasswordInput;

    [Header("Buttons")]
    [SerializeField] private Button registerButton;
    [SerializeField] private Button backToLoginButton;

    [Header("Status")]
    [SerializeField] private TMP_Text statusText;

    [Header("Scene Settings")]
    [SerializeField] private string loginSceneName = "LoginScene";

    private void Awake()
    {
        registerButton.onClick.AddListener(OnRegisterClicked);
        backToLoginButton.onClick.AddListener(OnBackClicked);
    }

    private void OnDestroy()
    {
        if (registerButton != null)
            registerButton.onClick.RemoveListener(OnRegisterClicked);

        if (backToLoginButton != null)
            backToLoginButton.onClick.RemoveListener(OnBackClicked);
    }

    private void OnRegisterClicked()
    {
        string username = usernameInput.text.Trim();
        string email = emailInput.text.Trim();
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(confirmPassword))
        {
            SetStatus("Please complete all fields.");
            return;
        }

        if (username.Length < 3 || username.Length > 24)
        {
            SetStatus("Username must be 3-24 characters.");
            return;
        }

        if (password.Length < 6)
        {
            SetStatus("Password must contain at least 6 characters.");
            return;
        }

        if (password != confirmPassword)
        {
            SetStatus("Passwords do not match.");
            return;
        }

        if (AuthManager.Instance == null)
        {
            SetStatus("Authentication system unavailable.");
            Debug.LogError("[RegisterUI] AuthManager not found!");
            return;
        }

        SetLoading(true);
        SetStatus("Creating your account...");

        AuthManager.Instance.Register(
            email,
            password,
            username,
            (success, message) =>
            {
                SetLoading(false);
                SetStatus(message);

                if (success)
                {
                    Debug.Log("[RegisterUI] Registration successful!");

                    // Account is created and profile is saved.
                    // Return to Login so the player can sign in.
                }
                else
                {
                    Debug.LogWarning(
                        "[RegisterUI] Registration failed: " + message
                    );
                }
            }
        );
    }

    private void OnBackClicked()
    {
        SceneManager.LoadScene(loginSceneName);
    }

    private void SetLoading(bool loading)
    {
        registerButton.interactable = !loading;
        backToLoginButton.interactable = !loading;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
