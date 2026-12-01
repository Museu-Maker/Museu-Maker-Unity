using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Networking;

public class VideoVisualizer : MonoBehaviour
{
    public static VideoVisualizer Instance;

    [Header("Painéis")] [SerializeField] private GameObject panel;
    [SerializeField] private GameObject infoPanel;

    [Header("Vídeo")] [SerializeField] private VideoPlayer player;
    [SerializeField] private RectTransform screen;
    [SerializeField] private RectTransform safeAreaRect;

    [Header("Informações")] [SerializeField]
    private TMP_Text title;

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
  

    [Header("Controles")] [SerializeField] private Button playPauseButton;
    [SerializeField] private Image playPauseImage;
    [SerializeField] private Sprite[] playPauseSprites;

    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text currentTimeText;
    [SerializeField] private TMP_Text durationText;

    [SerializeField] private Button backButton;
    [SerializeField] private Button forwardButton;

    [SerializeField] private TMP_Dropdown speedDropdown;

    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumeText;

    [Header("Auto Hide")] [SerializeField] private GameObject controls;
    [SerializeField] private float hideDelay = 2f;

    private Vector2 lastMousePosition;
    private float mouseIdleTime;
    private bool controlsHidden;

    private string link = "https://www.youtube.com/@maracartemaker/videos";

    private bool isDraggingSlider;
    private bool isPrepared;

    private VideosManager videosManager => VideosManager.Instance;
    private string audioDescriptionUrl;
    private bool hasAudioDescription;
    private bool resumeVideoAfterNarration;
    private AudioClip audioDescriptionClip;
    private bool isLoadingAudioDescription;
    private bool playWhenAudioDescriptionLoads;
    private int audioDescriptionRequestVersion;

    private void Awake()
    {
        Instance = this;

        infoPanel.SetActive(false);
        panel.SetActive(false);
        SetAudioDescriptionControls(false);

        if (Application.isMobilePlatform)
            lastMousePosition = Touchscreen.current.position.value;
        else
            lastMousePosition = Mouse.current.position.value;

        Cursor.visible = true;

        player.prepareCompleted += OnVideoPrepared;

        // Eventos
        progressSlider.onValueChanged.AddListener(OnProgressChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        if (speedDropdown != null)
            speedDropdown.onValueChanged.AddListener(OnSpeedChanged);

        // Valores iniciais
        volumeSlider.value = 1f;

        SetupSpeedDropdown();
        UpdatePlayPauseButton(false);
    }

    private void OnEnable()
    {
        AudioManager.OnNarrationPlaybackChanged += OnNarrationPlaybackChanged;
    }

    private void OnDisable()
    {
        AudioManager.OnNarrationPlaybackChanged -= OnNarrationPlaybackChanged;
    }

    private void Update()
    {
        if (!isPrepared || player == null)
            return;

        // =========================
        // PROGRESSO DO VÍDEO
        // =========================

        if (!isDraggingSlider && player.length > 0)
        {
            progressSlider.value =
                (float)(player.time / player.length);
        }

        currentTimeText.text = FormatTime(player.time);
        durationText.text = FormatTime(player.length);


        // =========================
        // AUTO HIDE
        // =========================

        HandleMouseVisibility();

        UpdateAudioDescriptionProgress();
    }

    private void HandleMouseVisibility()
    {
        Vector2 currentMousePosition;
        
        if (Application.isMobilePlatform)
            currentMousePosition = Touchscreen.current.position.value;
        else
            currentMousePosition = Mouse.current.position.value;


        // Mouse se moveu
        if (currentMousePosition != lastMousePosition)
        {
            lastMousePosition = currentMousePosition;
            mouseIdleTime = 0f;

            ShowControls();

            return;
        }

        // Mouse parado
        mouseIdleTime += Time.unscaledDeltaTime;

        if (mouseIdleTime >= hideDelay && !controlsHidden)
        {
            HideControls();
        }
    }

    public void HideControls()
    {
        if (controls == null)
            return;

        controls.SetActive(false);

        Cursor.visible = false;

        controlsHidden = true;
    }

    public void ShowControls()
    {
        if (controls == null)
            return;

        controls.SetActive(true);

        Cursor.visible = true;

        controlsHidden = false;
        mouseIdleTime = 0f;
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        isPrepared = true;

        FitVideoToScreen();

        progressSlider.value = 0f;
        currentTimeText.text = "00:00";
        durationText.text = FormatTime(vp.length);

        vp.Play();

        AudioManager.Instance.TogglePlayMusic();

        UpdatePlayPauseButton(true);
    }

    private void FitVideoToScreen()
    {
        if (safeAreaRect == null)
            return;

        float videoWidth = player.width;
        float videoHeight = player.height;

        if (videoWidth <= 0 || videoHeight <= 0)
            return;

        float videoAspect = videoWidth / videoHeight;

        float availableWidth = safeAreaRect.rect.width;
        float availableHeight = safeAreaRect.rect.height;

        float availableAspect = availableWidth / availableHeight;

        float newWidth;
        float newHeight;

        if (availableAspect > videoAspect)
        {
            // Usa toda a altura disponível
            newHeight = availableHeight;
            newWidth = newHeight * videoAspect;
        }
        else
        {
            // Usa toda a largura disponível
            newWidth = availableWidth;
            newHeight = newWidth / videoAspect;
        }

        screen.anchorMin = new Vector2(0.5f, 0.5f);
        screen.anchorMax = new Vector2(0.5f, 0.5f);
        screen.pivot = new Vector2(0.5f, 0.5f);

        screen.sizeDelta = new Vector2(newWidth, newHeight);
        screen.anchoredPosition = Vector2.zero;
    }

    public void Show(VideoData video)
    {
        panel.SetActive(true);

        isPrepared = false;

        player.Stop();
        player.url = videosManager.GetMovieURL(video.id);
        AudioManager.Instance?.StopNarration();
        hasAudioDescription = video.hasAudioDescription;
        audioDescriptionUrl = hasAudioDescription ? videosManager.GetAudioDescriptionURL(video.id) : "";
        ResetAudioDescriptionLoad();
        SetAudioDescriptionControls(hasAudioDescription);

        if (hasAudioDescription)
            StartCoroutine(LoadAudioDescription(audioDescriptionUrl, audioDescriptionRequestVersion));

        // Reset dos controles
        progressSlider.value = 0f;
        currentTimeText.text = "00:00";
        durationText.text = "00:00";

        player.playbackSpeed = 1f;

        if (speedDropdown != null)
            speedDropdown.value = 2; // 1x

        if (video.HasInfo)
        {
            infoButton.SetActive(true);

            title.text = video.title;
            description.text = video.description;
           LoadTechniques(video.techniques);
            author.text = $"<b>Autor(es):</b> {video.author}";
        }
        else
        {
            infoButton.SetActive(false);
        }

        player.Prepare();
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
        ResetAudioDescriptionLoad();
        ResetAudioDescriptionProgress();
        player.Stop();

        isPrepared = false;

        panel.SetActive(false);
        infoPanel.SetActive(false);

        player.url = null;

        title.text = null;
        description.text = null;
        ClearTechniques();
        author.text = null;

        infoButton.SetActive(false);

        progressSlider.value = 0f;
        currentTimeText.text = "00:00";
        durationText.text = "00:00";

        UpdatePlayPauseButton(false);

        ShowControls();
        Cursor.visible = true;


        AudioManager.Instance.TogglePlayMusic();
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

        playWhenAudioDescriptionLoads = true;

        if (audioDescriptionClip != null)
        {
            PlayAudioDescription();
            return;
        }

        if (!isLoadingAudioDescription)
            StartCoroutine(LoadAudioDescription(audioDescriptionUrl, audioDescriptionRequestVersion));
    }

    private IEnumerator LoadAudioDescription(string url, int requestVersion)
    {
        isLoadingAudioDescription = true;

        using UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG);
        yield return request.SendWebRequest();

        if (requestVersion != audioDescriptionRequestVersion)
            yield break;

        isLoadingAudioDescription = false;

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Erro ao carregar audiodescrição: {request.error}");
            yield break;
        }

        audioDescriptionClip = DownloadHandlerAudioClip.GetContent(request);
        UpdateAudioDescriptionProgress(null);

        if (playWhenAudioDescriptionLoads)
            PlayAudioDescription();
    }

    private void PlayAudioDescription()
    {
        if (audioDescriptionClip == null)
            return;

        playWhenAudioDescriptionLoads = false;
        resumeVideoAfterNarration = isPrepared && player.isPlaying;

        if (resumeVideoAfterNarration)
            player.Pause();

        AudioManager.Instance?.PlayNarration(audioDescriptionClip);
    }

    private void UpdateAudioDescriptionProgress()
    {
        AudioSource source = AudioManager.Instance?.NarrationSource;
        if (source == null || source.clip != audioDescriptionClip || !source.isPlaying)
            return;

        UpdateAudioDescriptionProgress(source);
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

    private void ResetAudioDescriptionLoad()
    {
        audioDescriptionRequestVersion++;
        audioDescriptionClip = null;
        isLoadingAudioDescription = false;
        playWhenAudioDescriptionLoads = false;
        resumeVideoAfterNarration = false;
    }

    private void UpdateAudioDescriptionProgress(AudioSource source)
    {
        if (audioDescriptionClip == null || audioDescriptionClip.length <= 0f)
            return;

        float currentTime = source != null ? source.time : 0f;
        float remainingTime = Mathf.Max(0f, audioDescriptionClip.length - currentTime);

        if (audioDescriptionSlider != null)
            audioDescriptionSlider.value = Mathf.Clamp01(currentTime / audioDescriptionClip.length);

        if (audioDescriptionTime != null)
            audioDescriptionTime.text = FormatTime(remainingTime);
    }

    private void OnNarrationPlaybackChanged(bool isPlaying)
    {
        UpdateAudioDescriptionButton(isPlaying);

        if (!isPlaying && resumeVideoAfterNarration && isPrepared)
        {
            player.Play();
            resumeVideoAfterNarration = false;
        }
    }

    private void UpdateAudioDescriptionButton(bool isPlaying)
    {
        if (audioDescriptionButtonImage == null || audioDescriptionPlayPauseSprites == null || audioDescriptionPlayPauseSprites.Length < 2)
            return;

        audioDescriptionButtonImage.sprite = isPlaying
            ? audioDescriptionPlayPauseSprites[0]
            : audioDescriptionPlayPauseSprites[1];
    }

    // =========================================================
    // PLAY / PAUSE
    // =========================================================

    public void TogglePlayPause()
    {
        if (!isPrepared)
            return;

        if (player.isPlaying)
        {
            player.Pause();
            UpdatePlayPauseButton(false);
        }
        else
        {
            player.Play();
            UpdatePlayPauseButton(true);
        }
    }

    private void UpdatePlayPauseButton(bool playing)
    {
        if (playPauseImage == null)
            return;

        playPauseImage.sprite = playing ? playPauseSprites[0] : playPauseSprites[1];
    }

    // =========================================================
    // AVANÇAR / VOLTAR
    // =========================================================

    public void SkipForward()
    {
        if (!isPrepared)
            return;

        player.time = Mathf.Min(
            (float)(player.time + 10f),
            (float)player.length
        );
    }

    public void SkipBackward()
    {
        if (!isPrepared)
            return;

        player.time = Mathf.Max(
            (float)(player.time - 10f),
            0f
        );
    }

    // =========================================================
    // BARRA DE PROGRESSO
    // =========================================================

    public void StartDraggingProgress()
    {
        isDraggingSlider = true;
    }

    public void StopDraggingProgress()
    {
        isDraggingSlider = false;

        if (!isPrepared || player.length <= 0)
            return;

        player.time = progressSlider.value * player.length;
    }

    private void OnProgressChanged(float value)
    {
        if (!isDraggingSlider || !isPrepared)
            return;

        double time = value * player.length;

        currentTimeText.text = FormatTime(time);
    }

    // =========================================================
    // VELOCIDADE
    // =========================================================

    private void SetupSpeedDropdown()
    {
        if (speedDropdown == null)
            return;

        speedDropdown.ClearOptions();

        speedDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "0.5x",
            "0.75x",
            "1x",
            "1.25x",
            "1.5x",
            "2x"
        });

        speedDropdown.value = 2;
    }

    private void OnSpeedChanged(int index)
    {
        if (!isPrepared)
            return;

        switch (index)
        {
            case 0:
                player.playbackSpeed = 0.5f;
                break;

            case 1:
                player.playbackSpeed = 0.75f;
                break;

            case 2:
                player.playbackSpeed = 1f;
                break;

            case 3:
                player.playbackSpeed = 1.25f;
                break;

            case 4:
                player.playbackSpeed = 1.5f;
                break;

            case 5:
                player.playbackSpeed = 2f;
                break;
        }
    }

    // =========================================================
    // VOLUME
    // =========================================================

    private void OnVolumeChanged(float value)
    {
        if (player == null)
            return;

        player.SetDirectAudioVolume(0, value);

        if (volumeText != null)
        {
            volumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
    }


    // =========================================================
    // INFO
    // =========================================================

    public void ToggleInfoPanel()
    {
        if (infoPanel.activeSelf)
            infoPanel.SetActive(false);
        else
            infoPanel.SetActive(true);
    }

    public void OpenURL()
    {
        if (!string.IsNullOrEmpty(link))
            Application.OpenURL(link);
    }

    // =========================================================
    // UTIL
    // =========================================================

    private string FormatTime(double seconds)
    {
        if (double.IsNaN(seconds) || seconds < 0)
            return "00:00";

        int totalSeconds = Mathf.FloorToInt((float)seconds);

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int secs = totalSeconds % 60;

        if (hours > 0)
            return $"{hours:00}:{minutes:00}:{secs:00}";

        return $"{minutes:00}:{secs:00}";
    }
}
