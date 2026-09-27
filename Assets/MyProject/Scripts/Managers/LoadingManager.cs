using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public static LoadingManager Instance;

    [Header("UI")] [SerializeField] private GameObject loadingPanel;
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private Image loadingImage;
    [SerializeField] private TMP_Text loadingText;

    private int activeRequests = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Hide();
    }

    private void Update()
    {
        if (
            loadingPanel != null &&
            loadingPanel.activeSelf &&
            loadingImage != null
        )
        {
            loadingImage.transform.Rotate(
                0f,
                0f,
                -180f * Time.deltaTime
            );
        }
    }

    public void RequestStarted()
    {
        activeRequests++;

        Show();
    }

    public void RequestFinished()
    {
        activeRequests--;

        if (activeRequests < 0)
            activeRequests = 0;

        if (activeRequests == 0)
            Hide();
    }

    private void Show()
    {
        loadingPanel?.SetActive(true);
        backgroundPanel?.SetActive(true);
        Cursor.visible = false;
    }

    private void Hide()
    {
        loadingPanel?.SetActive(false);
        backgroundPanel?.SetActive(false);

        if (progressSlider != null)
            progressSlider.value = 0f;


        Cursor.visible = true;
    }

    public void SetProgress(float progress)
    {
        if (progressSlider != null)
            progressSlider.value = progress;
    }

    public void SetText(string text)
    {
        if (loadingText != null)
            loadingText.text = text;
    }
}