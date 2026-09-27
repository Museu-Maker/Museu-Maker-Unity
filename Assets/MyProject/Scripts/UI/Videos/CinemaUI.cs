using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CinemaUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private TMP_Text anualTheme; 
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_InputField searchInput;
    private VideosManager videosManager => VideosManager.Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private List<VideoIndexItem> videos = new();
    
    private GridLayoutGroup layoutGroup => content.GetComponent<GridLayoutGroup>();
    IEnumerator Start()
    {
        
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
        
        
        float lines = (videos.Count / layoutGroup.constraintCount);
        if (videos.Count % layoutGroup.constraintCount != 0)
            lines++;
        float artSize = layoutGroup.cellSize.y + layoutGroup.spacing.y;
        
        float contentSize = lines * artSize;
        
        content.sizeDelta = new Vector2(0, contentSize);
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