using System.Collections;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public static GameBootstrap Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartGame()
    {
        StartCoroutine(Initialize());
    }

    private IEnumerator Initialize()
    {
        Debug.Log(
            "Inicializando Museu Maker..."
        );

        // =====================================================
        // TEMAS
        // =====================================================

        yield return StartCoroutine(
            ThemeManager.Instance.LoadJSON()
        );

        if (!ThemeManager.Instance.IsLoaded)
        {
            Debug.LogError(
                "Não foi possível carregar os temas."
            );

            yield break;
        }

        // =====================================================
        // OBRAS
        // =====================================================

        yield return StartCoroutine(
            ArtsManager.Instance.LoadIndex()
        );

        if (!ArtsManager.Instance.IsCurrentYearLoaded())
        {
            Debug.LogWarning(
                "Obras não puderam ser carregadas. " +
                "A Galeria ficará indisponível."
            );
        }

        // =====================================================
        // VÍDEOS
        // =====================================================

        yield return StartCoroutine(
            VideosManager.Instance.LoadIndex()
        );

        if (!VideosManager.Instance.IsCurrentYearLoaded())
        {
            Debug.LogWarning(
                "Vídeos não puderam ser carregados. " +
                "O Cinema ficará indisponível."
            );
        }

        // =====================================================
        // JOGO PRONTO
        // =====================================================

        Debug.Log(
            "Museu Maker inicializado."
        );

        // Aqui entra a ativação da tela inicial,
        // caso você tenha alguma.
    }
}