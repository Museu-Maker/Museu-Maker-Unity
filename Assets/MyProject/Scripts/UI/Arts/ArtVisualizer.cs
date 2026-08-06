using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ArtVisualizer : MonoBehaviour
{
    public static ArtVisualizer Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image image;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text technique;
    [SerializeField] private TMP_Text author;
    [SerializeField] private GameObject infoButton;
    private ArtsManager artsManager => ArtsManager.Instance;
    
    [SerializeField]
    private Button editButton;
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
        editButton.gameObject.SetActive(
            AdminManager.Instance.IsAdmin
        );
        if (art.HasInfo)
        {
            infoButton.SetActive(true);
            title.text = art.title;
            description.text = $"{art.description}";
            technique.text = $"<b>Técnica:</b> {art.technique}";
            author.text = $"<b>Autor(es):</b> {art.author}";
        }
        else
        {
            infoButton.SetActive(false);
        }


        StartCoroutine(artsManager.LoadSprite(url, sprite =>
        {
            if (sprite == null)
            {
                Destroy(gameObject);

                return;
            }

            image.sprite = sprite;
        })
         );
    }

    public void Close()
    {
        panel.SetActive(false);
        title.text = null;
        description.text = null;
        technique.text = null;
        author.text = null;
        image.sprite = defaultSprite;
    }
}