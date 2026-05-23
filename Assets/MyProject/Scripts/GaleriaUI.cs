using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GaleriaUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform content;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_InputField pesquisaInput;

    private List<ObraData> obras = new();

    private void Start()
    {
        GerenciadorDeObras.Instance.CarregarObras();

        obras = GerenciadorDeObras.Instance.obras;

        GerarGaleria(obras);

        pesquisaInput.onValueChanged.AddListener(Filtrar);
    }

    void GerarGaleria(List<ObraData> lista)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (ObraData obra in lista)
        {
            GameObject card = Instantiate(cardPrefab, content);

            CardObraUI ui = card.GetComponent<CardObraUI>();

            ui.Configurar(obra);
        }
    }

    void Filtrar(string texto)
    {
        texto = texto.ToLower();

        List<ObraData> filtradas = obras.FindAll(o =>
            o.titulo.ToLower().Contains(texto)
        );

        GerarGaleria(filtradas);
    }
}