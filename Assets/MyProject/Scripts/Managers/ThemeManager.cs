using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Networking;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;
    public int year;

    private string jsonURL = "https://alyssonsb.github.io/Museu-Maker-Assets/themes.json";

    private Dictionary<int, ThemeData> themes = new();
    public bool IsLoaded { get; private set; }
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }


        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator LoadJSON()
    {
        if (IsLoaded)
            yield break;

        UnityWebRequest request =
            UnityWebRequest.Get(jsonURL);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);

            yield break;
        }

        string json =
            request.downloadHandler.text;

        ThemeList list =
            JsonUtility.FromJson<ThemeList>(json);

        foreach (ThemeData theme in list.themes)
        {
            themes[theme.year] = theme;
        }

        IsLoaded = true;

        Debug.Log($"Temas carregados: {themes.Count}");

       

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
