using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class AdminUploadService : MonoBehaviour
{
    public static AdminUploadService Instance;

    [SerializeField]
    private string apiURL =
        "http://localhost:5219/api/assets";


    private void Awake()
    {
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
    public IEnumerator GetArt(
        int year,
        string id,
        System.Action<AssetDetailResponse> callback)
    {
        string url =
            $"{apiURL}/art/{year}/{id}";


        UnityWebRequest request =
            UnityWebRequest.Get(url);


        yield return request.SendWebRequest();


        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                request.error
            );

            yield break;
        }


        AssetDetailResponse data =
            JsonUtility.FromJson<AssetDetailResponse>(
                request.downloadHandler.text
            );


        callback?.Invoke(data);
    }
    public IEnumerator UpdateArt(
        int year,
        string id,
        byte[] image,
        UploadFormData data)
    {
        WWWForm form = new();


        form.AddField(
            "id",
            id
        );


        form.AddField(
            "year",
            year.ToString()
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


        foreach(string technique in data.techniques)
        {
            form.AddField(
                "techniques",
                technique
            );
        }



        if(image != null)
        {
            form.AddBinaryData(
                "image",
                image,
                "image.jpg",
                "image/jpeg"
            );
        }



        UnityWebRequest request =
            UnityWebRequest.Post(
                $"{apiURL}/update/art",
                form
            );


        request.method =
            UnityWebRequest.kHttpVerbPUT;



        Debug.Log(
            "Atualizando obra..."
        );


        yield return request.SendWebRequest();



        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(
                $"Erro update: {request.error}"
            );

            yield break;
        }



        Debug.Log(
            "Obra atualizada com sucesso!"
        );
    }

    public IEnumerator Upload(
        byte[] image,
        UploadFormData data,
        System.Action onSuccess
    )
    {
        WWWForm form = new();


        form.AddBinaryData(
            "image",
            image,
            "image.jpg",
            "image/jpeg"
        );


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


        foreach(string technique in data.techniques)
        {
            form.AddField(
                "techniques",
                technique
            );
        }


        UnityWebRequest request =
            UnityWebRequest.Post(
                apiURL,
                form
            );


        Debug.Log("Enviando obra...");


        yield return request.SendWebRequest();


        if(request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }


        Debug.Log(
            "Upload concluído!"
        );


        onSuccess?.Invoke();
    }
}