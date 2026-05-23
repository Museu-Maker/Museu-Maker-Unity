using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Navigation : MonoBehaviour
{
    [SerializeField] private string targetScene;

    void OnMouseDown()
    {
        LoadScene();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.None;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(targetScene);
    }

    public void SetYearGallery(int year)
    {
        GerenciadorDeObras.Instance.year = year;
    }
    public void SetYearCinema(int year)
    {
        //GerenciadorDeObras.Instance.year = year;
    }

    public void ExitGame()
    {
        Application.Quit();
    }


}