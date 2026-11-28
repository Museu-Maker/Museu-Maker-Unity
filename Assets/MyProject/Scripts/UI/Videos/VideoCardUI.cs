using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class VideoCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private TMP_Text title;
    [SerializeField] private string link;

    [Header("Indicadores")]
    [SerializeField] private GameObject informationIcon;
    [SerializeField] private GameObject audioDescriptionIcon;

    private VideosManager videosManager => VideosManager.Instance; 

    private string videoId;

    public void Setting(VideoIndexItem video)
    {
        videoId = video.id;

        SetIndicators(false, false);


        string url =
            videosManager.GetThumbURL(video.id);


        title.text =
            string.IsNullOrWhiteSpace(video.title)
                ? "Sem Título"
                : video.title;


        StartCoroutine(
            videosManager.LoadSprite(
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
            video.hasInformation,
            video.hasAudioDescription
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
        videosManager.StartCoroutine(
            videosManager.LoadMetadata(
                videoId,
                video =>
                {
                    if (video != null)
                    {
                        if (!AdminManager.Instance.IsAdmin)
                        {
                            VideoVisualizer.Instance.Show(video);
                        }
                        else
                        {
                            AdminPanel.Instance.EditVideo(
                                ThemeManager.Instance.year,
                                video.id
                            );
                        }
                    }
                }
            )
        );


        CinemaUI ui =
            FindFirstObjectByType<CinemaUI>();


        ui.gameObject.SetActive(false);
    }
}
