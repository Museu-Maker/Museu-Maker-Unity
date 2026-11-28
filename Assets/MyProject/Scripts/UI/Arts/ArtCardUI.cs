using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private TMP_Text title;

    [Header("Indicadores")]
    [SerializeField] private GameObject informationIcon;
    [SerializeField] private GameObject audioDescriptionIcon;

    private ArtsManager artsManager => ArtsManager.Instance;

    private string artId;


    public void Setting(ArtIndexItem art)
    {
        artId = art.id;

        SetIndicators(false, false);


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
                    if (sprite == null && !AdminManager.Instance.IsAdmin)
                    {
                        Destroy(gameObject);
                        return;
                    }

                    if (sprite == null && AdminManager.Instance.IsAdmin)
                    {
                        thumbnail.sprite = defaultSprite;
                        return;
                    }

                    thumbnail.sprite = sprite;
                }
            )
        );

        SetIndicators(
            art.hasInformation,
            art.hasAudioDescription
        );
    }

    private void SetIndicators(bool hasInformation, bool hasAudioDescription)
    {
        if (informationIcon != null)
            informationIcon.SetActive(hasInformation);

        if (audioDescriptionIcon != null)
            audioDescriptionIcon.SetActive(hasAudioDescription);
    }


    public void Open()
    {
        Debug.Log($"Abrindo arte: {artId}");

        if (AdminManager.Instance.IsAdmin)
        {
            AdminPanel.Instance.EditArt(
                ThemeManager.Instance.year,
                artId
            );

            GalleryUI ui = FindFirstObjectByType<GalleryUI>();

            if (ui != null)
                ui.gameObject.SetActive(false);

            return;
        }

        artsManager.StartCoroutine(
            artsManager.LoadMetadata(
                artId,
                art =>
                {
                    if (art == null)
                    {
                        Debug.LogError(
                            $"Não foi possível carregar os dados da obra {artId}."
                        );

                        return;
                    }

                    ArtVisualizer.Instance.Show(art);
                }
            )
        );

        GalleryUI gallery = FindFirstObjectByType<GalleryUI>();

        if (gallery != null)
            gallery.gameObject.SetActive(false);
    }

    void OnSucess()
    {
       Debug.Log("Arte Removida:" + artId);
    }
}
