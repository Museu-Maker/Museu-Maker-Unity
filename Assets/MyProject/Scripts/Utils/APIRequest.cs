using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public static class APIRequest
{
    public const int DefaultMaxAttempts = 5;

    /// <summary>
    /// Executa uma requisição GET com até 5 tentativas.
    /// Uma nova UnityWebRequest é criada a cada tentativa.
    /// </summary>
    public static IEnumerator SendGet(
        Func<UnityWebRequest> requestFactory,
        string loadingText = "Carregando...",
        Action<UnityWebRequest> callback = null,
        int maxAttempts = DefaultMaxAttempts,
        float retryDelay = 1f)
    {
        LoadingManager.Instance?.RequestStarted();

        LoadingManager.Instance?.SetText(
            loadingText
        );

        UnityWebRequest finalRequest = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            finalRequest = requestFactory();

            Debug.Log(
                $"API GET tentativa {attempt}/{maxAttempts}: " +
                $"{finalRequest.url}"
            );

            UnityWebRequestAsyncOperation operation =
                finalRequest.SendWebRequest();

            while (!operation.isDone)
            {
                LoadingManager.Instance?.SetProgress(
                    finalRequest.downloadProgress
                );

                yield return null;
            }

            LoadingManager.Instance?.SetProgress(1f);

            if (
                finalRequest.result ==
                UnityWebRequest.Result.Success
            )
            {
                Debug.Log(
                    $"API respondeu na tentativa {attempt}."
                );

                callback?.Invoke(finalRequest);

                LoadingManager.Instance?.RequestFinished();

                yield break;
            }

            Debug.LogWarning(
                $"Falha na tentativa {attempt}/{maxAttempts}:\n" +
                $"{finalRequest.error}\n" +
                $"URL: {finalRequest.url}"
            );

            if (attempt < maxAttempts)
            {
                LoadingManager.Instance?.SetText(
                    $"{loadingText}\n" +
                    $"Tentando novamente ({attempt + 1}/{maxAttempts})..."
                );

                yield return new WaitForSeconds(retryDelay);
            }
        }

        Debug.LogError(
            $"API falhou após {maxAttempts} tentativas."
        );

        callback?.Invoke(finalRequest);

        LoadingManager.Instance?.RequestFinished();
    }


    /// <summary>
    /// Requisição normal, sem retry automático.
    /// Útil para POST, PUT, DELETE etc.
    /// </summary>
    public static IEnumerator Send(
        UnityWebRequest request,
        string loadingText = "Carregando...",
        Action<UnityWebRequest> callback = null)
    {
        LoadingManager.Instance?.RequestStarted();

        LoadingManager.Instance?.SetText(
            loadingText
        );

        UnityWebRequestAsyncOperation operation =
            request.SendWebRequest();

        while (!operation.isDone)
        {
            LoadingManager.Instance?.SetProgress(
                request.downloadProgress
            );

            yield return null;
        }

        LoadingManager.Instance?.SetProgress(1f);

        callback?.Invoke(request);

        LoadingManager.Instance?.RequestFinished();
    }
}