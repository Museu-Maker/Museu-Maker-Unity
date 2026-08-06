using UnityEngine;

public class AdminManager : MonoBehaviour
{
    public static AdminManager Instance;


    [SerializeField]
    private string adminPassword = "artemaker@123";


    public bool IsAdmin { get; private set; }


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public bool CheckPassword(string password)
    {
        if(password == adminPassword)
        {
            IsAdmin = true;

            Debug.Log("Modo Admin ativado");

            return true;
        }


        Debug.Log("Senha incorreta");

        return false;
    }


    public void Logout()
    {
        IsAdmin = false;
    }
}