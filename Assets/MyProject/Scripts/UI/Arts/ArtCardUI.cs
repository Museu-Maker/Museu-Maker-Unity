using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ArtCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text title;
    private ArtsManager artsManager => ArtsManager.Instance;

    private ArtData artData;
     
    public void Setting(ArtData art)
    {
        string url = artsManager.GetThumbURL(art);

        artData = art;

        title.text = string.IsNullOrWhiteSpace(art.title) ? "Sem Título" : art.title;

        StartCoroutine(artsManager.LoadSprite(url, sprite =>{
                if (sprite == null)
                {
                    Destroy(gameObject);

                    return;
                }

                thumbnail.sprite = sprite;
            })
        );
    }

    public void Open()
    {
        ArtVisualizer.Instance.Show(artData);
        GalleryUI ui = FindFirstObjectByType<GalleryUI>();
        ui.gameObject.SetActive(false);
    }
}