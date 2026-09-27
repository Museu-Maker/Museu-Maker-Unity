using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class AdminLoginPanel : MonoBehaviour
{
    public static AdminLoginPanel Instance;

    [SerializeField]
    private TMP_InputField passwordInput;

    [SerializeField]
    private GameObject adminNavigation;

    [SerializeField]
    private GameObject loginPanel;

    [SerializeField]
    private GameObject logoutButton;

    [SerializeField]
    private GameObject loginButton;

    private int clickAdminCount = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (!Application.isFocused)
            return;

        if (
            Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame &&
            loginPanel.activeSelf
        )
        {
            Login(); 
        }

        bool isAdmin =
            AdminManager.Instance != null &&
            AdminManager.Instance.IsAdmin;

        Navigation navigation =
            adminNavigation.GetComponent<Navigation>();

        if (navigation != null)
        {
            navigation.targetScene =
                isAdmin
                    ? "3.Pencil"
                    : "1.Outside";
        }

        logoutButton.SetActive(isAdmin);
        loginButton.SetActive(!isAdmin);
    }

    public void Login()
    {
        string password =
            passwordInput.text;

        if (string.IsNullOrEmpty(password))
        {
            Debug.LogWarning(
                "Digite uma senha."
            );

            return;
        }

        loginButton.SetActive(false);

        AdminManager.Instance.CheckPassword(
            password,
            success =>
            {
                loginButton.SetActive(true);

                if (success)
                {
                    Debug.Log(
                        "Login realizado com sucesso."
                    );

                    Close();
                }
                else
                {
                    Debug.LogWarning(
                        "Não foi possível autenticar."
                    );

                    passwordInput.Select();
                    passwordInput.ActivateInputField();
                }
            }
        );
    }

    public void Logout()
    {
        AdminManager.Instance.Logout();

        Close();
    }

    public void ClickAdmin()
    {
        clickAdminCount++;

        if (clickAdminCount >= 5)
        {
            clickAdminCount = 0;

            Open();
        }
    }

    public void Close()
    {
        loginPanel.SetActive(false);
    }

    public void Open()
    {
        loginPanel.SetActive(true);

        passwordInput.text = "";

        passwordInput.ActivateInputField();
    }
}