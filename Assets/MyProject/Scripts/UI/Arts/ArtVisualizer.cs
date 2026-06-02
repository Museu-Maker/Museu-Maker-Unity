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
    [SerializeField] private GameObject infoButton;
    private ArtsManager artsManager => ArtsManager.Instance;
    private void Awake()
    {
        Instance = this;
        image.sprite = defaultSprite;
        panel.SetActive(false);
    }

    public void Show(ArtData art)
    {
        string url = artsManager.GetImagemURL(art);

        panel.SetActive(true);

        if (art.HasInfo)
        {
            infoButton.SetActive(true);
            title.text = art.title;
            description.text =
            $"{art.description}\n\n" +
            $"<b>Técnica:</b> {art.technique}\n\n" +
            $"<align=\"right\">{art.author}</align>";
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

        image.sprite = defaultSprite;
    }
}