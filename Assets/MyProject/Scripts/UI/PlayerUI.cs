using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance;
    [SerializeField] public GameObject settingsPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleShowSettings();
        }
    }

    public void ToggleShowSettings()
    {
        if (settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            settingsPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
    }
}

