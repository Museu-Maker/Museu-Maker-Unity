using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ArtsManager : MonoBehaviour
{
    public static ArtsManager Instance;

    private ThemeManager themeManager =>
        ThemeManager.Instance;


    private string apiURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/arts";


    private Dictionary<int, List<ArtIndexItem>> artsByYear =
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
        int year = themeManager.year;

        if (loadedYears.Contains(year))
            yield break;

        string url = $"{apiURL}/{year}?v={DateTime.UtcNow.Ticks}";

        Debug.Log(
            $"Baixando índice de obras: {url}"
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
                $"Erro ao carregar índice após várias tentativas:\n" +
                $"{finalRequest?.error}"
            );

            yield break;
        }

        ArtIndex index =
            JsonUtility.FromJson<ArtIndex>(
                finalRequest.downloadHandler.text
            );

        if (index == null || index.items == null)
        {
            Debug.LogError(
                "Índice de obras inválido."
            );

            yield break;
        }

        artsByYear[year] =
            new List<ArtIndexItem>(
                index.items
            );

        loadedYears.Add(year);

        Debug.Log(
            $"Index {year} carregado com " +
            $"{index.items.Length} obras."
        );
    }


    // =========================================================
    // URLS DA API
    // =========================================================

    public string GetMetadataURL(string id)
    {
        return $"{apiURL}/{themeManager.year}/{id}";
    }

    public string GetThumbURL(string id)
    {
        return $"{apiURL}/{themeManager.year}/{id}/thumb";
    }

    public string GetImageURL(string id)
    {
        return $"{apiURL}/{themeManager.year}/{id}/image";
    }

    public string GetAudioDescriptionURL(string id)
    {
        return $"{apiURL}/{themeManager.year}/{id}/audio-description";
    }


    // =========================================================
    // GET ARTS
    // =========================================================

    public List<ArtIndexItem> GetArts()
    {
        if (
            artsByYear.ContainsKey(
                themeManager.year
            )
        )
        {
            return artsByYear[
                themeManager.year
            ];
        }


        return new List<ArtIndexItem>();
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
            "Carregando Obras...",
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
                $"Erro ao carregar imagem após várias tentativas:\n" +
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
        System.Action<ArtData> callback)
    {
        string url =
            GetMetadataURL(id);

        Debug.Log(
            $"Baixando obra pela API: {url}"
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
                $"Erro metadata após várias tentativas:\n" +
                $"{finalRequest?.error}"
            );

            callback?.Invoke(null);

            yield break;
        }

        ArtData data;

        try
        {
            data =
                JsonUtility.FromJson<ArtData>(
                    finalRequest.downloadHandler.text
                );
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"Erro ao interpretar metadata da obra {id}:\n{e}"
            );

            callback?.Invoke(null);

            yield break;
        }

        if (data == null)
        {
            Debug.LogError(
                $"Metadata vazia para a obra: {id}"
            );

            callback?.Invoke(null);

            yield break;
        }

        Debug.Log(
            $"Metadata carregada: {data.id} - {data.title}"
        );

        callback?.Invoke(data);
    }


    // =========================================================
    // CACHE
    // =========================================================

    public void ClearCache()
    {
        spriteCache.Clear();

        Debug.Log(
            "Cache de obras limpo."
        );
    }
}
