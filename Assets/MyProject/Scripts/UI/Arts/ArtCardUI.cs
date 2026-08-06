using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text title;

    private ArtsManager artsManager => ArtsManager.Instance;

    private string artId;


    public void Setting(ArtIndexItem art)
    {
        artId = art.id;


        string url =
            artsManager.GetThumbURL(art.id);


        title.text =
            string.IsNullOrWhiteSpace(art.title)
                ? "Sem Título"
                : art.title;



        StartCoroutine(
            artsManager.LoadSprite(
                url,
                sprite =>
                {
                    if (sprite == null)
                    {
                        Destroy(gameObject);
                        return;
                    }


                    thumbnail.sprite = sprite;
                }
            )
        );
    }


    public void Open()
    {
        Debug.Log($"Abrindo arte: {artId}");

        artsManager.StartCoroutine(
            artsManager.LoadMetadata(
                artId,
                art =>
                {
                    Debug.Log($"Metadata recebido: {art}");

                    if (art != null)
                    {
                        if (!AdminManager.Instance.IsAdmin)
                        {
                            ArtVisualizer.Instance.Show(art);
                        }
                        else
                        {
                            AdminPanel.Instance.EditArt(
                                ThemeManager.Instance.year,
                                art.id
                            );
                        }
                    }
                }
            )
        );



        GalleryUI ui =
        FindFirstObjectByType<GalleryUI>();

        ui.gameObject.SetActive(false);

    }
}