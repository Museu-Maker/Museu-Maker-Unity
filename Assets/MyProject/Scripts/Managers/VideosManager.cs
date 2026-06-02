using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class VideosManager : MonoBehaviour
{
    public static VideosManager Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private string baseURL = "https://alyssonsb.github.io/Museu-Maker-Assets/videos/";
    private string jsonURL = "https://alyssonsb.github.io/Museu-Maker-Assets/json/";

    private Dictionary<int, List<VideoData>> videosByYear = new();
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

        UnityWebRequest request = UnityWebRequest.Get($"{jsonURL}{themeManager.year}/videos.json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        string json = request.downloadHandler.text;

        VideoList list = JsonUtility.FromJson<VideoList>(json);

        videosByYear[themeManager.year] = new List<VideoData>(list.videos);

        loadedYears.Add(themeManager.year);

        Debug.Log($"JSON {themeManager.year} carregado com {list.videos.Length} vídeos.");

    }

    public List<VideoData> GetVideos()
    {
        if (videosByYear.ContainsKey(themeManager.year)) return videosByYear[themeManager.year];

        return new List<VideoData>();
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

    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log("Cache de vídeos limpo.");
    }

    public string GetThumbURL(VideoData video)
    {
        return $"{baseURL}{themeManager.year}/thumbs/{video.id}.jpg";
    }
}