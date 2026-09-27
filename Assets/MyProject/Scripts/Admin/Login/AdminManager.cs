using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class AdminManager : MonoBehaviour
{
    public static AdminManager Instance;

    private const string apiUrl =
        "https://museu-maker-adminapi-t2pg.onrender.com/api/admin";

    [field: SerializeField]
    public bool IsAdmin { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void CheckPassword(
        string password,
        Action<bool> callback)
    {
        StartCoroutine(
            Login(password, callback)
        );
    }

    private IEnumerator Login(
        string password,
        Action<bool> callback)
    {
        AdminLoginRequest data =
            new AdminLoginRequest
            {
                password = password
            };

        string json =
            JsonUtility.ToJson(data);

        using UnityWebRequest request =
            new UnityWebRequest(
                $"{apiUrl}/login",
                "POST"
            );

        byte[] body =
            Encoding.UTF8.GetBytes(json);

        request.uploadHandler =
            new UploadHandlerRaw(body);

        request.downloadHandler =
            new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json"
        );

        Debug.Log(
            $"Autenticando em {apiUrl}/login"
        );

        yield return request.SendWebRequest();

        Debug.Log(
            $"Login respondeu: " +
            $"{request.responseCode} - " +
            $"{request.downloadHandler.text}"
        );

        if (
            request.result ==
            UnityWebRequest.Result.Success
        )
        {
            IsAdmin = true;

            Debug.Log(
                "Modo Admin ativado."
            );

            callback?.Invoke(true);

            yield break;
        }

        IsAdmin = false;

        if (request.responseCode == 401)
        {
            Debug.Log(
                "Senha incorreta."
            );
        }
        else
        {
            Debug.LogError(
                $"Erro ao autenticar: " +
                $"{request.responseCode} - " +
                $"{request.error}"
            );
        }

        callback?.Invoke(false);
    }

    public void Logout()
    {
        IsAdmin = false;

        Debug.Log(
            "Modo Admin desativado."
        );
    }
}

[Serializable]
public class AdminLoginRequest
{
    public string password;
}