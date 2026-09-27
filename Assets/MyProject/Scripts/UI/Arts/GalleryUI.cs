using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;

public class GalleryUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private TMP_Text anualTheme;
    [SerializeField] private RectTransform content; 
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_InputField searchInput;
    private ArtsManager artsManager => ArtsManager.Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private List<ArtIndexItem> arts = new();
    
    private GridLayoutGroup layoutGroup => content.GetComponent<GridLayoutGroup>();

    IEnumerator Start()
    {
        yield return StartCoroutine(themeManager.LoadJSON());

        ThemeData currentTheme = themeManager.GetTheme();
        
        if(currentTheme != null)
        {
            anualTheme.text = currentTheme.title;
        }



        yield return StartCoroutine(
            artsManager.LoadIndex()
        );


        arts = artsManager.GetArts();


        GenerateGallery(arts);

        searchInput.onValueChanged.AddListener(Filter);
    }

    void GenerateGallery(List<ArtIndexItem> list)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (ArtIndexItem art in list)
        {
            GameObject card = Instantiate(cardPrefab, content);

            ArtCardUI ui = card.GetComponent<ArtCardUI>();

            ui.Setting(art);
        }

        float lines = (arts.Count / layoutGroup.constraintCount);
        if (arts.Count % layoutGroup.constraintCount != 0)
            lines++;
        
        float artSize = layoutGroup.cellSize.y + layoutGroup.spacing.y;
        
        float contentSize = lines * artSize;
        
        content.sizeDelta = new Vector2(0, contentSize);
    }

    void Filter(string text)
    {
        text = text.ToLower();


        List<ArtIndexItem> filtered =
            arts.FindAll(art =>
                art.title
                    .ToLower()
                    .Contains(text)
            );


        GenerateGallery(filtered);
    }
}