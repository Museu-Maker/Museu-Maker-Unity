using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class GalleryUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private TMP_Text anualTheme;
    [SerializeField] private Transform content; 
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private TMP_InputField searchInput;
    private ArtsManager artsManager => ArtsManager.Instance;
    private ThemeManager themeManager => ThemeManager.Instance;

    private List<ArtData> arts = new();

    IEnumerator Start()
    {
        yield return StartCoroutine(themeManager.LoadJSON());

        ThemeData currentTheme = themeManager.GetTheme();

        anualTheme.text = currentTheme.title;

        yield return StartCoroutine(artsManager.LoadJSON());

        arts = artsManager.GetArts();

        GenerateGallery(arts);

        searchInput.onValueChanged.AddListener(Filter);
    }

    void GenerateGallery(List<ArtData> list)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (ArtData art in list)
        {
            GameObject card = Instantiate(cardPrefab, content);

            ArtCardUI ui = card.GetComponent<ArtCardUI>();

            ui.Setting(art);
        }
    }

    void Filter(string text)
    {
        text = text.ToLower();

        List<ArtData> filters = arts.FindAll(o => o.title.ToLower().Contains(text));

        GenerateGallery(filters);
    }
}