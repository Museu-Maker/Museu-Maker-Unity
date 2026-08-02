using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoVisualizer : MonoBehaviour
{
    public static VideoVisualizer Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private VideoPlayer player;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text technique;
    [SerializeField] private TMP_Text author;
    [SerializeField] private GameObject infoButton;
    [SerializeField] private GameObject linkButton;
    private string link;
    private VideosManager videosManager => VideosManager.Instance;

    private void Awake()
    {
        Instance = this;
        infoPanel.SetActive(false);
        panel.SetActive(false);
    }

    public void Show(VideoData video)
    {
        panel.SetActive(true);

        player.url = videosManager.GetMovieURL(video.id);

        player.prepareCompleted += vp => { vp.Play(); };

        if (video.HasInfo)
        {
            infoButton.SetActive(true);
            title.text = video.title;
            description.text = $"{video.description}";
            technique.text = $"<b>Técnica:</b> {video.technique}";
            author.text = $"<b>Autor(es):</b> {video.author}";
            if(video.HasLink)
                linkButton.SetActive(true);
        }
        else
        {
            infoButton.SetActive(false);
        }
    }

    public void Close()
    {
        panel.SetActive(false);
        player.url = null;
        title.text = null;
        description.text = null;
        technique.text = null;
        author.text = null;
        infoButton.SetActive(false);
        linkButton.SetActive(false);
    }

    public void ToggleInfoPanel()
    {
        if(infoPanel.activeSelf)
            infoPanel.SetActive(false);
        else
            infoPanel.SetActive(true);
    }

    public void OpenURL()
    {
        Application.OpenURL(link);
    }
}