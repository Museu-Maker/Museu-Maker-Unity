using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ArtsManager : MonoBehaviour
{
    public static ArtsManager Instance;

    private ThemeManager themeManager => ThemeManager.Instance;

    private string baseURL = "https://alyssonsb.github.io/Museu-Maker-Assets/arts/";

    private Dictionary<int, List<ArtIndexItem>> artsByYear = new();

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


    public IEnumerator LoadIndex()
    {
        int year = themeManager.year;

        if (loadedYears.Contains(year))
            yield break;


        string url =
            $"{baseURL}{year}/index.json";


        UnityWebRequest request =
            UnityWebRequest.Get(url);


        yield return request.SendWebRequest();


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro ao carregar index:\n{request.error}"
            );

            yield break;
        }


        string json =
            request.downloadHandler.text;


        ArtIndex index =
            JsonUtility.FromJson<ArtIndex>(json);


        List<ArtIndexItem> items = new();


        foreach (ArtIndexItem item in index.items)
        {
            items.Add(item);
        }


        artsByYear[year] = items;

        loadedYears.Add(year);


        Debug.Log(
            $"Index {year} carregado com {items.Count} obras."
        );
    }



    public string GetMetadataURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/metadata.json";
    }


    public string GetThumbURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/thumb.jpg";
    }


    public string GetImageURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/image.jpg";
    }



    public List<ArtIndexItem> GetArts()
    {
        if (artsByYear.ContainsKey(themeManager.year))
            return artsByYear[themeManager.year];


        return new List<ArtIndexItem>();
    }



    public IEnumerator LoadSprite(
        string url,
        System.Action<Sprite> callback)
    {
        if (spriteCache.ContainsKey(url))
        {
            callback?.Invoke(spriteCache[url]);
            yield break;
        }


        UnityWebRequest request =
            UnityWebRequestTexture.GetTexture(url);


        yield return request.SendWebRequest();


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro ao carregar imagem:\n{url}\n{request.error}"
            );

            callback?.Invoke(null);

            yield break;
        }


        Texture2D texture =
            DownloadHandlerTexture.GetContent(request);


        Sprite sprite =
            Sprite.Create(
                texture,
                new Rect(
                    0,
                    0,
                    texture.width,
                    texture.height
                ),
                new Vector2(0.5f, 0.5f)
            );


        spriteCache[url] = sprite;


        callback?.Invoke(sprite);
    }
    
    public IEnumerator LoadMetadata(string id, System.Action<ArtData> callback)
    {
        string url = GetMetadataURL(id);
        Debug.Log($"Baixando metadata: {url}");

        UnityWebRequest request = UnityWebRequest.Get(url);
        
        
        request.timeout = 10;

        yield return request.SendWebRequest();
        Debug.Log($"Resultado metadata: {request.result}");
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Erro metadata:\n{request.error}");
            callback?.Invoke(null);
            yield break;
        }

        ArtData data =
            JsonUtility.FromJson<ArtData>(
                request.downloadHandler.text
            );
        Debug.Log($"Metadata carregado: {data.title}");
        callback?.Invoke(data);
    }



    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log("Cache limpo.");
    }
}