using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Navigation : MonoBehaviour
{
    [SerializeField]
    public string targetScene;

    [SerializeField]
    private GameObject clickImage;

    private bool loadingScene = false;

    private void OnMouseDown()
    {
        LoadScene(targetScene);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.None;

        if (clickImage)
            clickImage.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (clickImage)
            clickImage.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        if (loadingScene)
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning(
                "Navigation tentou carregar uma cena vazia."
            );
            
            StartCoroutine(
                LoadSceneRoutine(targetScene)
            );
            
            return;
        }

        StartCoroutine(
            LoadSceneRoutine(sceneName)
        );
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        loadingScene = true;

        // =====================================================
        // GALERIA
        // =====================================================

        if (sceneName == "4.Gallery")
        {
            Debug.Log(
                "Preparando entrada na Galeria..."
            );

            if (!ArtsManager.Instance.IsCurrentYearLoaded())
            {
                yield return StartCoroutine(
                    ArtsManager.Instance.LoadIndex()
                );
            }

            if (!ArtsManager.Instance.IsCurrentYearLoaded())
            {
                Debug.LogWarning(
                    "Não foi possível carregar as obras. " +
                    "Permanecendo no Museu."
                );

                loadingScene = false;

                yield break;
            }
        }

        // =====================================================
        // CINEMA
        // =====================================================

        if (sceneName == "5.Cinema")
        {
            Debug.Log(
                "Preparando entrada no Cinema..."
            );

            if (!VideosManager.Instance.IsCurrentYearLoaded())
            {
                yield return StartCoroutine(
                    VideosManager.Instance.LoadIndex()
                );
            }

            if (!VideosManager.Instance.IsCurrentYearLoaded())
            {
                Debug.LogWarning(
                    "Não foi possível carregar os vídeos. " +
                    "Permanecendo no Museu."
                );

                loadingScene = false;

                yield break;
            }
        }

        // =====================================================
        // CARREGAR CENA
        // =====================================================

        Debug.Log(
            $"Entrando na cena: {sceneName}"
        );

        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}