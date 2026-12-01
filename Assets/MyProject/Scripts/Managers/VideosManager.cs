using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class VideosManager : MonoBehaviour
{
    public static VideosManager Instance;

    private ThemeManager themeManager =>
        ThemeManager.Instance;


    private string apiURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/videos";


    private Dictionary<int, List<VideoIndexItem>> videosByYear =
        new();

    private HashSet<int> loadedYears =
        new();

    private Dictionary<string, Sprite> spriteCache =
        new();
    
    public bool IsYearLoaded(int year)
    {
        return loadedYears.Contains(year);
    }

    public bool IsCurrentYearLoaded()
    {
        return loadedYears.Contains(
            themeManager.year
        );
    }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    
    // =========================================================
    // INDEX
    // =========================================================

    public IEnumerator LoadIndex()
    {
        int year =
            themeManager.year;

        if (loadedYears.Contains(year))
            yield break;

        string url =
            $"{apiURL}/{year}?v={System.DateTime.UtcNow.Ticks}";

        Debug.Log(
            $"Baixando índice de vídeos: {url}"
        );

        UnityWebRequest finalRequest = null;

        yield return APIRequest.SendGet(
            () =>
            {
                UnityWebRequest request =
                    UnityWebRequest.Get(url);

                request.timeout = 10;

                return request;
            },
            "Carregando Lista...",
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
                $"Erro ao carregar índice de vídeos:\n" +
                $"{finalRequest?.error}"
            );

            yield break;
        }

        VideoIndex index =
            JsonUtility.FromJson<VideoIndex>(
                finalRequest.downloadHandler.text
            );

        if (
            index == null ||
            index.items == null
        )
        {
            Debug.LogError(
                "Índice de vídeos inválido."
            );

            yield break;
        }

        videosByYear[year] =
            new List<VideoIndexItem>(
                index.items
            );

        loadedYears.Add(year);

        Debug.Log(
            $"Index {year} carregado com " +
            $"{index.items.Length} vídeos."
        );
    }


    // =========================================================
    // GET VIDEOS
    // =========================================================

    public List<VideoIndexItem> GetVideos()
    {
        if (
            videosByYear.ContainsKey(
                themeManager.year
            )
        )
        {
            return videosByYear[
                themeManager.year
            ];
        }


        return new List<VideoIndexItem>();
    }


    // =========================================================
    // URLS DA API
    // =========================================================

    public string GetThumbURL(string id)
    {
        return
            $"{apiURL}/" +
            $"{themeManager.year}/{id}/thumb";
    }


    public string GetMovieURL(string id)
    {
#if UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX

        return
            $"{apiURL}/" +
            $"{themeManager.year}/{id}/webm";

#else

    return
        $"{apiURL}/" +
        $"{themeManager.year}/{id}/mp4";

#endif
    }


    public string GetMetadataURL(string id)
    {
        return
            $"{apiURL}/" +
            $"{themeManager.year}/{id}";
    }

    public string GetAudioDescriptionURL(string id)
    {
        return $"{apiURL}/{themeManager.year}/{id}/audio-description";
    }


    // =========================================================
    // SPRITE
    // =========================================================

    public IEnumerator LoadSprite(
        string url,
        System.Action<Sprite> callback)
    {
        if (spriteCache.ContainsKey(url))
        {
            callback?.Invoke(
                spriteCache[url]
            );

            yield break;
        }

        UnityWebRequest finalRequest = null;

        yield return APIRequest.SendGet(
            () =>
            {
                UnityWebRequest request =
                    UnityWebRequestTexture.GetTexture(url);

                request.timeout = 15;

                return request;
            },
            "Carregando Videos...",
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
                $"Erro ao carregar thumbnail após várias tentativas:\n" +
                $"{url}\n" +
                $"{finalRequest?.error}"
            );

            callback?.Invoke(null);

            yield break;
        }

        Texture2D texture =
            DownloadHandlerTexture.GetContent(
                finalRequest
            );

        Sprite sprite =
            Sprite.Create(
                texture,
                new Rect(
                    0,
                    0,
                    texture.width,
                    texture.height
                ),
                new Vector2(
                    0.5f,
                    0.5f
                )
            );

        spriteCache[url] = sprite;

        callback?.Invoke(sprite);
    }


    // =========================================================
    // METADATA
    // =========================================================

    public IEnumerator LoadMetadata(
        string id,
        System.Action<VideoData> callback)
    {
        string url =
            GetMetadataURL(id);

        Debug.Log(
            $"Baixando vídeo pela API: {url}"
        );

        UnityWebRequest finalRequest = null;

        yield return APIRequest.SendGet(
            () =>
            {
                UnityWebRequest request =
                    UnityWebRequest.Get(url);

                request.timeout = 10;

                return request;
            },
            "Carregando Informações...",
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
                $"Erro ao carregar metadata após várias tentativas:\n" +
                $"{finalRequest?.error}"
            );

            callback?.Invoke(null);

            yield break;
        }

        VideoData data;

        try
        {
            data =
                JsonUtility.FromJson<VideoData>(
                    finalRequest.downloadHandler.text
                );
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                $"Erro ao interpretar metadata do vídeo {id}:\n{e}"
            );

            callback?.Invoke(null);

            yield break;
        }

        if (data == null)
        {
            Debug.LogError(
                $"Metadata vazia para o vídeo: {id}"
            );

            callback?.Invoke(null);

            yield break;
        }

        callback?.Invoke(data);
    }


    // =========================================================
    // CACHE
    // =========================================================

    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log(
            "Cache de vídeos limpo."
        );
    }
}
