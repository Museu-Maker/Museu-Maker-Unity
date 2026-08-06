using UnityEngine;

public class AdminShortcut : MonoBehaviour
{
    public static AdminShortcut Instance;

    [SerializeField]
    public GameObject loginPanel;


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