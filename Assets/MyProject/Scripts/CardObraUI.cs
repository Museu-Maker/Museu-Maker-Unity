using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardObraUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text titulo;
    private GerenciadorDeObras gerenciador => GerenciadorDeObras.Instance;

    private ObraData dados;

    public void Configurar(ObraData obra)
    {
        dados = obra;
       
        titulo.text = obra.titulo;

        Sprite sprite = Resources.Load<Sprite>($"Arts/{gerenciador.year}/{obra.id}");
        
        if (sprite == null)
            Destroy(gameObject);
        else
            thumbnail.sprite = sprite;
        
    }

    public void Abrir()
    {
        VisualizadorObra.Instance.Mostrar(dados);
        GaleriaUI ui = FindFirstObjectByType<GaleriaUI>();
        ui.gameObject.SetActive(false);
    }
}