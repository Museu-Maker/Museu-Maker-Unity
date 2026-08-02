using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

public class VideosManager : MonoBehaviour
{
    public static VideosManager Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private string baseURL = "https://alyssonsb.github.io/Museu-Maker-Assets/videos/";

    private Dictionary<int, List<VideoIndexItem>> videosByYear = new();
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


        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }


        VideoIndex index =
            JsonUtility.FromJson<VideoIndex>(
                request.downloadHandler.text
            );


        videosByYear[year] =
            new List<VideoIndexItem>(index.items);


        loadedYears.Add(year);


        Debug.Log(
            $"Index {year} carregado com {index.items.Length} vídeos."
        );
    }

    public List<VideoIndexItem> GetVideos()
    {
        if(videosByYear.ContainsKey(themeManager.year))
            return videosByYear[themeManager.year];


        return new List<VideoIndexItem>();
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
            Debug.LogError($"Erro ao carregar thumbnail:\n{url}\n{request.error}");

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
    public IEnumerator LoadMetadata(
        string id,
        System.Action<VideoData> callback)
    {
        string url = GetMetadataURL(id);


        UnityWebRequest request =
            UnityWebRequest.Get(url);


        yield return request.SendWebRequest();


        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            callback?.Invoke(null);
            yield break;
        }


        VideoData data =
            JsonUtility.FromJson<VideoData>(
                request.downloadHandler.text
            );


        callback?.Invoke(data);
    }
    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log("Cache de vídeos limpo.");
    }

    public string GetThumbURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/thumb.jpg";
    }
    
    public string GetMovieURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/movie.mp4";
    }
    
    public string GetMetadataURL(string id)
    {
        return $"{baseURL}{themeManager.year}/{id}/metadata.json";
    }
}