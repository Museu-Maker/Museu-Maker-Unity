using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtVisualizer : MonoBehaviour
{
    public static ArtVisualizer Instance;

    [Header("Painel")]
    [SerializeField] private GameObject panel;

    [Header("Imagem")]
    [SerializeField] private Image image;
    [SerializeField] private Sprite defaultSprite;

    [Header("Informações")]
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text author;
    [SerializeField] private GameObject infoButton;

    [Header("Técnicas")]
    [SerializeField] private Transform techniquesContent;
    [SerializeField] private GameObject techniquePrefab;

    private ArtsManager artsManager => ArtsManager.Instance;

    private void Awake()
    {
        Instance = this;

        image.sprite = defaultSprite;
        panel.SetActive(false);
    }

    public void Show(ArtData art)
    {
        string url = artsManager.GetImageURL(art.id);

        panel.SetActive(true);

        if (art.HasInfo)
        {
            infoButton.SetActive(true);

            title.text = art.title;
            description.text = art.description;
            author.text = $"<b>Autor(es):</b> {art.author}";

            LoadTechniques(art.techniques);
        }
        else
        {
            infoButton.SetActive(false);

            ClearTechniques();
        }

        StartCoroutine(
            artsManager.LoadSprite(
                url,
                sprite =>
                {
                    if (sprite == null)
                    {
                        image.sprite = defaultSprite;
                        return;
                    }

                    image.sprite = sprite;
                }
            )
        );
    }

    private void LoadTechniques(string[] techniques)
    {
        ClearTechniques();

        if (techniques == null)
            return;

        foreach (string technique in techniques)
        {
            if (string.IsNullOrWhiteSpace(technique))
                continue;

            GameObject obj = Instantiate(
                techniquePrefab,
                techniquesContent
            );

            TechniqueDisplayUI tag =
                obj.GetComponent<TechniqueDisplayUI>();

            if (tag != null)
            {
                tag.Setup(technique);
            }
        }
    }

    private void ClearTechniques()
    {
        if (techniquesContent == null)
            return;

        foreach (Transform child in techniquesContent)
        {
            Destroy(child.gameObject);
        }
    }

    public void Close()
    {
        panel.SetActive(false);

        title.text = null;
        description.text = null;
        author.text = null;

        image.sprite = defaultSprite;

        ClearTechniques();
    }
}