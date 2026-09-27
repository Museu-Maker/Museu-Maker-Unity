using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;

    public int year = 2024;

    private string apiURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/catalog/themes";

    private Dictionary<int, ThemeData> themes = new();

    public bool IsLoaded { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public IEnumerator LoadJSON()
    {
        if (IsLoaded)
            yield break;

        Debug.Log(
            $"Baixando temas pela API: {apiURL}"
        );

        UnityWebRequest finalRequest = null;

        yield return APIRequest.SendGet(
            () =>
            {
                UnityWebRequest request =
                    UnityWebRequest.Get(apiURL);

                request.timeout = 10;

                return request;
            },
            "Carregando Temas...",
            request =>
            {
                finalRequest = request;
            }
        );

        if (
            finalRequest == null ||
            finalRequest.result !=
            UnityWebRequest.Result.Success
        )
        {
            Debug.LogError(
                $"Erro ao carregar temas após várias tentativas:\n" +
                $"{finalRequest?.error}"
            );

            yield break;
        }

        string json =
            finalRequest.downloadHandler.text;

        Debug.Log(
            $"Temas recebidos: {json}"
        );

        ThemeList list;

        try
        {
            list =
                JsonUtility.FromJson<ThemeList>(
                    json
                );
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                $"Erro ao interpretar temas:\n{e}"
            );

            yield break;
        }

        if (
            list == null ||
            list.themes == null
        )
        {
            Debug.LogError(
                "JSON de temas inválido."
            );

            yield break;
        }

        foreach (ThemeData theme in list.themes)
        {
            themes[theme.year] = theme;
        }

        IsLoaded = true;

        Debug.Log(
            $"Temas carregados pela API: {themes.Count}"
        );
    }


    public ThemeData GetTheme()
    {
        themes.TryGetValue(
            year,
            out ThemeData theme
        );

        return theme;
    }
}