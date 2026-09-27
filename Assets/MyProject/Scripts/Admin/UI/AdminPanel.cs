using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class AdminPanel : MonoBehaviour
{
    public static AdminPanel Instance;


    [SerializeField]
    private GameObject adminPanel;
    [SerializeField]
    private GameObject mainPanel;
    
    [SerializeField]
    private AdminArtForm artForm;
    [SerializeField]
    private AdminVideoForm videoForm;


    private void Awake()
    {
        Instance = this;

        adminPanel.SetActive(false);
    }

    private void Update()
    {
        if(!Application.isFocused)
            return;
        
        if(Keyboard.current.leftCtrlKey.IsPressed() && Keyboard.current.leftShiftKey.IsPressed())
            Open();
    }


    public void Open()
    {
        if(!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }

        mainPanel.SetActive(false);
        adminPanel.SetActive(true);
    }

    public void EditArt(int year, string id)
    {
        if (!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            Debug.LogError(
                "Não foi possível editar a obra: ID vazio."
            );

            return;
        }

        Open();

        if (artForm == null)
        {
            Debug.LogError(
                "AdminArtForm não está configurado no AdminPanel."
            );

            return;
        }

        artForm.EditArt(
            year,
            id
        );
    }
    
    public void EditVideo(
        int year,
        string id)
    {
        if (!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }

        Open();

        videoForm?.EditVideo(
            year,
            id
        );
    }

    public void Close()
    {
        
        videoForm?.ClearForm();
        artForm?.ClearForm();
        
        adminPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}