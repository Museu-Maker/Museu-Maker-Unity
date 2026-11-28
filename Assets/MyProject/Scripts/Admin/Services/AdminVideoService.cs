using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class AdminVideoService : MonoBehaviour
{
    public static AdminVideoService Instance;

    private string apiURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/videos";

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
    // GET
    // =========================================================

    public IEnumerator GetVideo(
        int year,
        string id,
        System.Action<VideoDetailResponse> callback)
    {
        string url =
            $"{apiURL}/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Get(url);


        yield return APIRequest.Send(request, "Carregando Vídeo...");


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro ao buscar vídeo: {request.error}\n" +
                $"Status: {request.responseCode}\n" +
                $"Resposta: {request.downloadHandler.text}"
            );

            yield break;
        }


        VideoDetailResponse data =
            JsonUtility.FromJson<VideoDetailResponse>(
                request.downloadHandler.text
            );


        callback?.Invoke(data);
    }


    // =========================================================
    // UPLOAD
    // =========================================================

    public IEnumerator UploadVideo(
        byte[] video,
        byte[] thumb,
        byte[] audioDescription,
        UploadFormData data,
        System.Action onSuccess)
    {
        WWWForm form = new();


        // VÍDEO = MP4
        form.AddBinaryData(
            "video",
            video,
            "movie.mp4",
            "video/mp4"
        );

        if (audioDescription != null && audioDescription.Length > 0)
            form.AddBinaryData("audioDescription", audioDescription, "audio-description.mp3", "audio/mpeg");


        // THUMBNAIL
        form.AddBinaryData(
            "thumb",
            thumb,
            "thumb.jpg",
            "image/jpeg"
        );


        AddFields(
            form,
            data
        );


        UnityWebRequest request =
            UnityWebRequest.Post(
                $"{apiURL}",
                form
            );


        Debug.Log(
            $"Enviando vídeo: {apiURL}"
        );


        yield return APIRequest.Send(request, "Enviando Vídeo...");


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro upload vídeo: {request.error}\n" +
                $"Status: {request.responseCode}\n" +
                $"Resposta: {request.downloadHandler.text}"
            );

            yield break;
        }


        Debug.Log(
            "Vídeo enviado com sucesso!"
        );


        onSuccess?.Invoke();
    }


    // =========================================================
    // UPDATE
    // =========================================================

    public IEnumerator UpdateVideo(
        int year,
        string id,
        byte[] video,
        byte[] thumb,
        byte[] audioDescription,
        UploadFormData data,
        System.Action onSuccess)
    {
        List<IMultipartFormSection> sections =
            new List<IMultipartFormSection>();


        // =====================================================
        // CAMPOS
        // =====================================================

        sections.Add(
            new MultipartFormDataSection(
                "year",
                data.year.ToString()
            )
        );


        sections.Add(
            new MultipartFormDataSection(
                "title",
                data.title
            )
        );


        sections.Add(
            new MultipartFormDataSection(
                "description",
                data.description
            )
        );


        sections.Add(
            new MultipartFormDataSection(
                "author",
                data.author
            )
        );


        foreach (string technique in data.techniques)
        {
            sections.Add(
                new MultipartFormDataSection(
                    "techniques",
                    technique
                )
            );
        }


        // =====================================================
        // VÍDEO — SOMENTE SE FOI ALTERADO
        // =====================================================

        if (
            video != null &&
            video.Length > 0
        )
        {
            sections.Add(
                new MultipartFormFileSection(
                    "video",
                    video,
                    "movie.mp4",
                    "video/mp4"
                )
            );
        }


        // =====================================================
        // THUMB — SOMENTE SE FOI ALTERADA
        // =====================================================

        if (
            thumb != null &&
            thumb.Length > 0
        )
        {
            sections.Add(
                new MultipartFormFileSection(
                    "thumb",
                    thumb,
                    "thumb.jpg",
                    "image/jpeg"
                )
            );
        }

        if (audioDescription != null && audioDescription.Length > 0)
            sections.Add(new MultipartFormFileSection("audioDescription", audioDescription, "audio-description.mp3", "audio/mpeg"));


        // =====================================================
        // URL
        // =====================================================

        string url =
            $"{apiURL}/{year}/{id}";


        // =====================================================
        // REQUEST
        // =====================================================

        UnityWebRequest request =
            UnityWebRequest.Post(
                url,
                sections
            );


        request.method =
            UnityWebRequest.kHttpVerbPUT;


        Debug.Log(
            $"Atualizando vídeo: {url}"
        );

        Debug.Log(
            $"Vídeo enviado: " +
            $"{video != null && video.Length > 0}"
        );

        Debug.Log(
            $"Thumb enviada: " +
            $"{thumb != null && thumb.Length > 0}"
        );


        yield return APIRequest.Send(request, "Atualizando Vídeo...");


        // =====================================================
        // RESULTADO
        // =====================================================

        if (
            request.result !=
            UnityWebRequest.Result.Success
        )
        {
            Debug.LogError(
                $"Erro update vídeo: {request.error}"
            );

            Debug.LogError(
                $"Status: {request.responseCode}"
            );

            Debug.LogError(
                $"Resposta da API: " +
                $"{request.downloadHandler.text}"
            );

            yield break;
        }


        Debug.Log(
            "Vídeo atualizado com sucesso!"
        );


        onSuccess?.Invoke();
    }


    // =========================================================
    // CAMPOS
    // =========================================================

    private void AddFields(
        WWWForm form,
        UploadFormData data)
    {
        form.AddField(
            "year",
            data.year.ToString()
        );


        form.AddField(
            "title",
            data.title
        );


        form.AddField(
            "description",
            data.description
        );


        form.AddField(
            "author",
            data.author
        );


        foreach (string technique in data.techniques)
        {
            form.AddField(
                "techniques",
                technique
            );
        }
    }


    // =========================================================
    // DELETE
    // =========================================================

    public IEnumerator DeleteVideo(
        int year,
        string id,
        System.Action onSuccess)
    {
        string url =
            $"{apiURL}/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Delete(url);


        Debug.Log(
            $"Excluindo vídeo: {url}"
        );


        yield return APIRequest.Send(request, "Excluindo Vídeo...");


        if (
            request.result !=
            UnityWebRequest.Result.Success
        )
        {
            Debug.LogError(
                $"Erro ao excluir vídeo: {request.error}"
            );

            Debug.LogError(
                $"Status: {request.responseCode}"
            );

            Debug.LogError(
                $"Resposta da API: " +
                $"{request.downloadHandler.text}"
            );

            yield break;
        }


        Debug.Log(
            "Vídeo excluído com sucesso!"
        );


        onSuccess?.Invoke();
    }
}
