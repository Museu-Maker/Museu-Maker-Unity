using UnityEngine;

public class AdminEditButton : MonoBehaviour
{
    [SerializeField]
    private int year;

    [SerializeField]
    private string id;


    public void EditArt()
    {
        if(!AdminManager.Instance.IsAdmin)
        {
            Debug.Log("Usuário não é admin.");
            return;
        }


        AdminPanel.Instance.EditArt(
            year,
            id
        );
    }
}