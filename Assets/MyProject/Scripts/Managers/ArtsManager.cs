using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ArtsManager : MonoBehaviour
{ 
    public static ArtsManager Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private string baseURL = "https://alyssonsb.github.io/Museu-Maker-Assets/arts/";
    private string jsonURL = "https://alyssonsb.github.io/Museu-Maker-Assets/json/";

    private Dictionary<int, List<ArtData>> artsByYear = new();
    private HashSet<int> loadedYears = new();

    private Dictionary<string, Sprite> spriteCache = new();


    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator LoadJSON()
    {
        if (loadedYears.Contains(themeManager.year)) yield break;

        UnityWebRequest request = UnityWebRequest.Get($"{jsonURL}{themeManager.year}/arts.json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        string json = request.downloadHandler.text;

        ArtList list = JsonUtility.FromJson<ArtList>(json);

        artsByYear[themeManager.year] = new List<ArtData>(list.arts);

        loadedYears.Add(themeManager.year);

        Debug.Log($"JSON {themeManager.year} carregado com {list.arts.Length} obras.");


    }

    public string GetThumbURL(ArtData art)
    {
        return $"{baseURL}{themeManager.year}/thumbs/{art.id}.jpg";
    }

    public string GetImagemURL(ArtData art)
    {
        return $"{baseURL}{themeManager.year}/full/{art.id}.jpg";
    }

    public List<ArtData> GetArts()
    {
        if (artsByYear.ContainsKey(themeManager.year)) return artsByYear[themeManager.year];

        return new List<ArtData>();
    }

    public IEnumerator LoadSprite(string url, System.Action<Sprite> callback)
    {
        if (spriteCache.ContainsKey(url))
        {
            callback?.Invoke(spriteCache[url]);

            yield break;
        }

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Erro ao carregar imagem:\n{url}\n{request.error}");

            callback?.Invoke(null);

            yield break;
        }

        Texture2D texture = DownloadHandlerTexture.GetContent(request);

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(
                0,
                0,
                texture.width,
                texture.height
            ),
            new Vector2(0.5f, 0.5f)
        );

        spriteCache.Add(url, sprite);

        callback?.Invoke(sprite);
    }
    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log("Cache limpo.");
    }
}