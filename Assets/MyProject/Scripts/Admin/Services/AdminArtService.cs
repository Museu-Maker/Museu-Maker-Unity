using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class AdminArtService : MonoBehaviour
{
    public static AdminArtService Instance;

    private string apiURL =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/arts";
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

    public IEnumerator GetArt(
        int year,
        string id,
        System.Action<ArtDetailResponse> callback)
    {
        string url =
            $"{apiURL}/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Get(url);


        yield return APIRequest.Send(request, "Carregando Obra...");


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro ao buscar obra: {request.error}\n" +
                $"Status: {request.responseCode}\n" +
                $"Resposta: {request.downloadHandler.text}"
            );

            yield break;
        }


        ArtDetailResponse data =
            JsonUtility.FromJson<ArtDetailResponse>(
                request.downloadHandler.text
            );


        callback?.Invoke(data);
    }


    // =========================================================
    // UPLOAD
    // =========================================================

    public IEnumerator UploadArt(
        byte[] image,
        byte[] audioDescription,
        UploadFormData data,
        System.Action onSuccess)
    {
        WWWForm form = new();


        form.AddBinaryData(
            "image",
            image,
            "image.jpg",
            "image/jpeg"
        );

        if (audioDescription != null && audioDescription.Length > 0)
            form.AddBinaryData("audioDescription", audioDescription, "audio-description.mp3", "audio/mpeg");


        AddFields(
            form,
            data
        );


        // POST /api/arts
        UnityWebRequest request =
            UnityWebRequest.Post(
                apiURL,
                form
            );


        Debug.Log(
            $"Enviando obra: {apiURL}"
        );


        yield return APIRequest.Send(request, "Enviando Obra...");


        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro upload obra: {request.error}\n" +
                $"Status: {request.responseCode}\n" +
                $"Resposta: {request.downloadHandler.text}"
            );

            yield break;
        }


        Debug.Log(
            "Obra enviada com sucesso!"
        );


        onSuccess?.Invoke();
    }


    // =========================================================
    // UPDATE
    // =========================================================

    public IEnumerator UpdateArt(
        int year,
        string id,
        byte[] image,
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
        // IMAGEM
        // =====================================================

        if (
            image != null &&
            image.Length > 0
        )
        {
            sections.Add(
                new MultipartFormFileSection(
                    "image",
                    image,
                    "image.jpg",
                    "image/jpeg"
                )
            );
        }

        if (audioDescription != null && audioDescription.Length > 0)
            sections.Add(new MultipartFormFileSection("audioDescription", audioDescription, "audio-description.mp3", "audio/mpeg"));


        // PUT /api/arts/{year}/{id}
        string url =
            $"{apiURL}/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Post(
                url,
                sections
            );


        request.method =
            UnityWebRequest.kHttpVerbPUT;


        Debug.Log(
            $"Atualizando obra: {url}"
        );


        Debug.Log(
            $"Imagem enviada: " +
            $"{image != null && image.Length > 0}"
        );


        yield return APIRequest.Send(request, "Atualizando Obra...");


        if (
            request.result !=
            UnityWebRequest.Result.Success
        )
        {
            Debug.LogError(
                $"Erro update obra: {request.error}"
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
            "Obra atualizada com sucesso!"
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

    public IEnumerator DeleteArt(
        int year,
        string id,
        System.Action onSuccess)
    {
        string url =
            $"{apiURL}/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Delete(url);


        Debug.Log(
            $"Excluindo obra: {url}"
        );


        yield return APIRequest.Send(request, "Excluindo Obra...");


        if (
            request.result !=
            UnityWebRequest.Result.Success
        )
        {
            Debug.LogError(
                $"Erro ao excluir obra: {request.error}"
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
            "Obra excluída com sucesso!"
        );


        onSuccess?.Invoke();
    }
}
