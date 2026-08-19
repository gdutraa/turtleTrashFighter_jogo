using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuLoginController : MonoBehaviour
{
    [Header("Inputs")]
    [SerializeField]
    private TMP_InputField usernameInput;

    [SerializeField]
    private TMP_InputField passwordInput;

    [Header("Feedback")]
    [SerializeField]
    private TMP_Text feedbackLabel;

    [Header("Buttons")]
    [SerializeField]
    private Button loginButton;

    [Header("Audio")]
    [SerializeField]
    private AudioClip buttonClickClip;

    [SerializeField]
    private AudioClip loginSuccessClip;

    private RemoteSaveService remoteSaveService;

    [SerializeField]
    private MenuUIController menuUIController;

    private void Awake()
    {
        remoteSaveService = FindFirstObjectByType<RemoteSaveService>();

        if (remoteSaveService == null)
            Debug.LogError("RemoteSaveService não encontrado na cena!");

    }

    private void OnEnable()
    {
        if (menuUIController != null)
            RemoteSaveService.OnLoginSuccess += menuUIController.ShowMainMenu;

        RemoteSaveService.OnLoginSuccess += HandleLoginSuccess;

        if (loginButton != null)
        {
            loginButton.onClick.AddListener(PlayButtonClickSound);
            loginButton.onClick.AddListener(Login);
        }
    }

    private void OnDisable()
    {
        if (menuUIController != null)
            RemoteSaveService.OnLoginSuccess -= menuUIController.ShowMainMenu;

        RemoteSaveService.OnLoginSuccess -= HandleLoginSuccess;

        if (loginButton != null)
        {
            loginButton.onClick.RemoveListener(PlayButtonClickSound);
            loginButton.onClick.RemoveListener(Login);
        }
    }

    public void Login()
    {
        Debug.Log("BOTAO CLICADO");

        if (usernameInput == null || passwordInput == null)
        {
            Debug.LogError("Input não encontrado");
            return;
        }

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        Debug.Log("Usuario: " + username);

        remoteSaveService.Login(username, password);
    }

    public void PlayButtonClickSound()
    {
        if (AudioSettingsManager.getInstance() != null)
            AudioSettingsManager.getInstance().PlaySfx(buttonClickClip);
    }

    private void HandleLoginSuccess()
    {
        if (AudioSettingsManager.getInstance() != null)
            AudioSettingsManager.getInstance().PlaySfx(loginSuccessClip);
    }

    private void SetFeedback(string message)
    {
        if (feedbackLabel != null)
            feedbackLabel.text = message;
    }
}
