using UnityEngine;

public class AdminShortcut : MonoBehaviour
{
    [SerializeField]
    private GameObject loginPanel;


    private void Update()
    {
        if(!Application.isFocused)
            return;
        if(
            Input.GetKey(KeyCode.A) &&
            Input.GetKey(KeyCode.Alpha1) &&
            Input.GetKey(KeyCode.Alpha0) &&
            Input.GetKey(KeyCode.L)
        )
        {
            loginPanel.SetActive(true);
        }
    }
}