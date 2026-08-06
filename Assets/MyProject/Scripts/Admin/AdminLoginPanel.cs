using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class AdminLoginPanel : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField input;

    [SerializeField]
    public GameObject panel;


    private void OnEnable()
    {
        input.text = "";
        input.ActivateInputField();
    }


    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Return))
        {
            Login();
        }
    }


    private void Login()
    {
        bool result =
            AdminManager.Instance
                .CheckPassword(input.text);


        if(result)
        {
            Close();
            Destroy(gameObject);
        }
        else
        {
            Close();
        }
    }


    public void Close()
    {
        panel.SetActive(false);
    }
}