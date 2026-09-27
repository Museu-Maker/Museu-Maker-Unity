using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class APIBootstrap : MonoBehaviour
{
    public static APIBootstrap Instance;

    [SerializeField]
    private string healthURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/health";

    [SerializeField]
    private float retryDelay = 2f;

    [SerializeField]
    private int timeout = 30;

    private bool apiReady;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(Boot());
    }

    private IEnumerator Boot()
    {
        LoadingManager.Instance?.RequestStarted();

        LoadingManager.Instance?.SetText(
            "Iniciando Museu Maker..."
        );

        LoadingManager.Instance?.SetProgress(0f);

        int attempt = 0;

        while (!apiReady)
        {
            attempt++;

            LoadingManager.Instance?.SetText(
                $"Conectando ao servidor...\n" +
                $"Tentativa {attempt}"
            );

            yield return StartCoroutine(
                CheckAPI()
            );

            if (!apiReady)
            {
                LoadingManager.Instance?.SetText(
                    "Servidor iniciando...\n" +
                    "Aguarde..."
                );

                LoadingManager.Instance?.SetProgress(0f);

                yield return new WaitForSeconds(
                    retryDelay
                );
            }
        }

        LoadingManager.Instance?.SetProgress(1f);

        LoadingManager.Instance?.SetText(
            "Servidor conectado!"
        );

        yield return new WaitForSeconds(0.3f);

        LoadingManager.Instance?.RequestFinished();

        StartGame();
    }

    private IEnumerator CheckAPI()
    {
        using UnityWebRequest request =
            UnityWebRequest.Get(healthURL);

        request.timeout = timeout;

        UnityWebRequestAsyncOperation operation =
            request.SendWebRequest();

        while (!operation.isDone)
        {
            LoadingManager.Instance?.SetProgress(
                request.downloadProgress
            );

            yield return null;
        }

        if (
            request.result ==
            UnityWebRequest.Result.Success
        )
        {
            apiReady = true;

            Debug.Log(
                "API acordada e disponível."
            );

            yield break;
        }

        Debug.LogWarning(
            $"API ainda não disponível:\n" +
            $"{request.error}"
        );
    }

    private void StartGame()
    {
        Debug.Log(
            "API pronta. Iniciando Museu Maker."
        );

        GameBootstrap.Instance.StartGame();
    }
}