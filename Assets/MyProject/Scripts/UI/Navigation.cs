using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Navigation : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private GameObject clickImage;
    private ThemeManager themeManager => ThemeManager.Instance;
     
    void OnMouseDown()
    {
        LoadScene();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.None;
        if (clickImage) clickImage.SetActive(true);
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (clickImage) clickImage.SetActive(false);
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(targetScene);
    }

    public void SetYear(int year)
    {
        themeManager.year = year;
    }

    public void ExitGame()
    {
        Application.Quit();
    }


}