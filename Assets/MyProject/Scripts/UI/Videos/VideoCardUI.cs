using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class VideoCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text title;
    [SerializeField] private string link;

    private VideosManager videosManager => VideosManager.Instance; 

    private string videoId;

    public void Setting(VideoIndexItem video)
    {
        videoId = video.id;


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
                    if(sprite == null)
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
        videosManager.StartCoroutine(
            videosManager.LoadMetadata(
                videoId,
                video =>
                {
                    if(video != null)
                        VideoVisualizer.Instance.Show(video);
                }
            )
        );


        CinemaUI ui =
            FindFirstObjectByType<CinemaUI>();


        ui.gameObject.SetActive(false);
    }
}