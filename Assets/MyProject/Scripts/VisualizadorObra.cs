using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VisualizadorObra : MonoBehaviour
{
    public static VisualizadorObra Instance;

    [SerializeField] private GameObject painel;
    [SerializeField] private Image imagem;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text descricao;
    private GerenciadorDeObras gerenciador => GerenciadorDeObras.Instance;
    private void Awake()
    {
        Instance = this;

        painel.SetActive(false);
    }

    public void Mostrar(ObraData obra)
    {
        painel.SetActive(true);

        titulo.text = obra.titulo;

        descricao.text =
            $"{obra.descricao}\n\n" +
            $"<b>Técnica:</b> {obra.tecnica}\n\n" +
            $"<align=\"right\">{obra.autor}</align>";

        imagem.sprite = Resources.Load<Sprite>($"Arts/{gerenciador.year}/{obra.id}");
    }

    public void Fechar()
    {
        painel.SetActive(false);
    }
}