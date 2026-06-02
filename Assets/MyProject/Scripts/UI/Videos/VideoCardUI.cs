using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class VideoCardUI : MonoBehaviour
{
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text title;

    private VideosManager videosManager => VideosManager.Instance; 

    private VideoData videoData;

    public void Setting(VideoData video)
    {
        videoData = video;

        title.text = string.IsNullOrWhiteSpace(video.title) ? "Sem Título" : video.title;

        string url = videosManager.GetThumbURL(video);

        StartCoroutine(videosManager.LoadSprite(url, sprite =>{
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
        if (!videoData.HasLink)
        {
            Debug.LogWarning($"Vídeo {videoData.id} sem link.");

            return;
        }

        Application.OpenURL(videoData.link);
    }
}