using System.Collections.Generic;
using UnityEngine;

public class GerenciadorDeObras : MonoBehaviour
{
    public static GerenciadorDeObras Instance;
    public int year = 2024;

    private string baseURL = "https://alyssonsb.github.io/Museu-Maker-Assets/";

    public List<ObraData> obras = new();

    public string GetThumbURL(ObraData obra)
    {
        return $"{baseURL}arts/thumbs/{obra.id}.webp";
    }

    public string GetImagemURL(ObraData obra)
    {
        return $"{baseURL}arts/full/{obra.id}.webp";
    }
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

    public void CarregarObras()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>($"Datas/obras{year}");

        if (jsonFile == null)
        {
            Debug.LogError("JSON não encontrado.");
            return;
        }

        ListaDeObras lista = JsonUtility.FromJson<ListaDeObras>(jsonFile.text);

        obras = new List<ObraData>(lista.obras);
    }
}