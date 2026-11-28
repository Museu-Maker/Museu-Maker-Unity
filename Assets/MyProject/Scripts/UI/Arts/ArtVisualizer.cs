using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class ArtVisualizer : MonoBehaviour
{
    public static ArtVisualizer Instance;

    [Header("Painel")]
    [SerializeField] private GameObject panel;

    [Header("Imagem")]
    [SerializeField] private Image image;
    [SerializeField] private Sprite defaultSprite;

    [Header("Informações")]
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text author;
    [SerializeField] private GameObject infoButton;

    [Header("Audiodescrição")]
    [SerializeField] private GameObject audioDescriptionControls;
    [SerializeField] private Image audioDescriptionButtonImage;
    [SerializeField] private Sprite[] audioDescriptionPlayPauseSprites;
    [SerializeField] private Slider audioDescriptionSlider;
    [SerializeField] private TMP_Text audioDescriptionTime;

    [Header("Técnicas")]
    [SerializeField] private Transform techniquesContent;
    [SerializeField] private GameObject techniquePrefab;

    private ArtsManager artsManager => ArtsManager.Instance;
    private string audioDescriptionUrl;
    private bool hasAudioDescription;

    private void Awake()
    {
        Instance = this;

        image.sprite = defaultSprite;
        panel.SetActive(false);
        SetAudioDescriptionControls(false);
    }

    private void OnEnable()
    {
        AudioManager.OnNarrationPlaybackChanged += OnNarrationPlaybackChanged;
    }

    private void OnDisable()
    {
        AudioManager.OnNarrationPlaybackChanged -= OnNarrationPlaybackChanged;
    }

    public void Show(ArtData art)
    {
        string url = artsManager.GetImageURL(art.id);

        panel.SetActive(true);

        AudioManager.Instance?.StopNarration();
        hasAudioDescription = art.hasAudioDescription;
        audioDescriptionUrl = hasAudioDescription ? artsManager.GetAudioDescriptionURL(art.id) : "";
        SetAudioDescriptionControls(hasAudioDescription);

        if (art.HasInfo)
        {
            infoButton.SetActive(true);

            title.text = art.title;
            description.text = art.description;
            author.text = $"<b>Autor(es):</b> {art.author}";

            LoadTechniques(art.techniques);
        }
        else
        {
            infoButton.SetActive(false);

            ClearTechniques();
        }

        StartCoroutine(
            artsManager.LoadSprite(
                url,
                sprite =>
                {
                    if (sprite == null)
                    {
                        image.sprite = defaultSprite;
                        return;
                    }

                    image.sprite = sprite;
                }
            )
        );
    }

    private void Update()
    {
        AudioSource source = AudioManager.Instance?.NarrationSource;
        if (source == null || source.clip == null || !source.isPlaying)
            return;

        if (audioDescriptionSlider != null)
            audioDescriptionSlider.value = source.time / source.clip.length;

        if (audioDescriptionTime != null)
            audioDescriptionTime.text = FormatTime(source.clip.length - source.time);
    }

    public void ToggleAudioDescription()
    {
        AudioSource source = AudioManager.Instance?.NarrationSource;
        if (!hasAudioDescription || source == null)
            return;

        if (source.isPlaying)
        {
            AudioManager.Instance.StopNarration();
            ResetAudioDescriptionProgress();
            return;
        }

        StartCoroutine(LoadAndPlayAudioDescription());
    }

    private IEnumerator LoadAndPlayAudioDescription()
    {
        using UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(audioDescriptionUrl, AudioType.MPEG);
        ((DownloadHandlerAudioClip)request.downloadHandler).streamAudio = true;
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Erro ao carregar audiodescrição: {request.error}");
            yield break;
        }

        AudioManager.Instance?.PlayNarration(DownloadHandlerAudioClip.GetContent(request));
    }

    private void SetAudioDescriptionControls(bool visible)
    {
        if (audioDescriptionControls != null)
            audioDescriptionControls.SetActive(visible);

        ResetAudioDescriptionProgress();
        UpdateAudioDescriptionButton(false);
    }

    private void ResetAudioDescriptionProgress()
    {
        if (audioDescriptionSlider != null)
            audioDescriptionSlider.value = 0f;
        if (audioDescriptionTime != null)
            audioDescriptionTime.text = "00:00";
    }

    private void OnNarrationPlaybackChanged(bool isPlaying)
    {
        UpdateAudioDescriptionButton(isPlaying);
    }

    private void UpdateAudioDescriptionButton(bool isPlaying)
    {
        if (audioDescriptionButtonImage == null || audioDescriptionPlayPauseSprites == null || audioDescriptionPlayPauseSprites.Length < 2)
            return;

        audioDescriptionButtonImage.sprite = isPlaying
            ? audioDescriptionPlayPauseSprites[0]
            : audioDescriptionPlayPauseSprites[1];
    }

    private string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }

    private void LoadTechniques(string[] techniques)
    {
        ClearTechniques();

        if (techniques == null)
            return;

        foreach (string technique in techniques)
        {
            if (string.IsNullOrWhiteSpace(technique))
                continue;

            GameObject obj = Instantiate(
                techniquePrefab,
                techniquesContent
            );

            TechniqueDisplayUI tag =
                obj.GetComponent<TechniqueDisplayUI>();

            if (tag != null)
            {
                tag.Setup(technique);
            }
        }
    }

    private void ClearTechniques()
    {
        if (techniquesContent == null)
            return;

        foreach (Transform child in techniquesContent)
        {
            Destroy(child.gameObject);
        }
    }

    public void Close()
    {
        AudioManager.Instance?.StopNarration();
        ResetAudioDescriptionProgress();
        panel.SetActive(false);

        title.text = null;
        description.text = null;
        author.text = null;

        image.sprite = defaultSprite;

        ClearTechniques();
    }
}
