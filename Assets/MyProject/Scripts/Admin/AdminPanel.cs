using UnityEngine;


public class AdminPanel : MonoBehaviour
{
    public static AdminPanel Instance;


    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private AdminUploadForm uploadForm;


    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }



    public void Open()
    {
        if(!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }


        panel.SetActive(true);
    }

    public void EditArt(int year, string id)
    {
        if(!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }


        panel.SetActive(true);


        uploadForm.EditArt(
            year,
            id
        );
    }

    public void Close()
    {
        panel.SetActive(false);
    }
}