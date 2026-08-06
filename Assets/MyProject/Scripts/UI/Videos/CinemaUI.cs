using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CinemaUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private TMP_Text anualTheme; 
    [SerializeField] private Transform content;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_InputField searchInput;
    private VideosManager videosManager => VideosManager.Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private List<VideoIndexItem> videos = new();
    
    [SerializeField]
    private GameObject adminButton;

    IEnumerator Start()
    {
        adminButton.SetActive(
            AdminManager.Instance.IsAdmin
        );
        
        yield return StartCoroutine(themeManager.LoadJSON());

        ThemeData currentTheme = themeManager.GetTheme();

        anualTheme.text = currentTheme.title;

        yield return StartCoroutine(videosManager.LoadIndex());
        
        videos = videosManager.GetVideos();

        GenerateCinema(videos);

        searchInput.onValueChanged.AddListener(Filter);
    }

    void GenerateCinema(List<VideoIndexItem> list)
    {
        foreach(Transform child in content)
            Destroy(child.gameObject);


        foreach(VideoIndexItem video in list)
        {
            GameObject card =
                Instantiate(cardPrefab, content);


            VideoCardUI ui =
                card.GetComponent<VideoCardUI>();


            ui.Setting(video);
        }
    }

    void Filter(string text)
    {
        text = text.ToLower();


        List<VideoIndexItem> filtered =
            videos.FindAll(v =>
                v.title.ToLower().Contains(text)
            );


        GenerateCinema(filtered);
    }
}