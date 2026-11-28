using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdminVideoForm : MonoBehaviour, ITechniqueOwner
{
    private ThemeManager themeManager => ThemeManager.Instance;
    
    [Header("Campos")]

    [SerializeField]
    private TMP_Dropdown yearDropdown;

    [SerializeField]
    private TMP_Text anualTheme;
    
    [SerializeField]
    private TMP_InputField titleInput;

    [SerializeField]
    private TMP_InputField descriptionInput;

    [SerializeField]
    private TMP_InputField authorInput;


    [Header("Thumbnail")]

    [SerializeField]
    private Image thumbnailPreview;
    
    [Header("Vídeo")]

    [SerializeField]
    private TMP_Text videoFileInfo;


    [Header("Techniques")]

    [SerializeField]
    private TMP_Dropdown techniqueDropdown;

    [SerializeField]
    private Transform techniquesContainer;

    [SerializeField]
    private GameObject techniqueTagPrefab;


    [Header("Configuração")]

    [SerializeField]
    private TMP_Text uploadButtonText;

    [Header("Audiodescrição")]
    [SerializeField] private TMP_Text audioFileInfo;


    private readonly List<string> techniques = new();

    private byte[] selectedVideoBytes;
    private byte[] selectedAudioBytes;

    private byte[] selectedThumbBytes;
    private byte[] currentThumbBytes;

    private bool editing;

    private string editingId;

    private int editingYear;


    // =========================================================
    // TÉCNICAS
    // =========================================================

    public void AddTechnique()
    {
        string selected =
            techniqueDropdown.options[
                techniqueDropdown.value
            ].text;


        if (techniques.Contains(selected))
            return;


        techniques.Add(selected);


        GameObject obj =
            Instantiate(
                techniqueTagPrefab,
                techniquesContainer
            );


        TechniqueTagUI tag =
            obj.GetComponent<TechniqueTagUI>();


        tag.Setup(
            selected,
            this
        );
    }


    public void RemoveTechnique(
        string technique)
    {
        techniques.Remove(technique);
    }


    // =========================================================
    // UPLOAD
    // =========================================================

    public void Upload()
    {
        UploadFormData data =
            GetData();


        // =====================================================
        // UPDATE
        // =====================================================

        if (editing)
        {
            StartCoroutine(
                AdminVideoService.Instance.UpdateVideo(
                    editingYear,
                    editingId,
                    selectedVideoBytes,
                    selectedThumbBytes,
                    selectedAudioBytes,
                    data,
                    ClearForm
                )
            );

            return;
        }


        // =====================================================
        // NOVO VÍDEO
        // =====================================================

        if (
            selectedVideoBytes == null ||
            selectedVideoBytes.Length == 0
        )
        {
            Debug.Log(
                "Vídeo obrigatório para um novo vídeo."
            );

            return;
        }


        if (
            selectedThumbBytes == null ||
            selectedThumbBytes.Length == 0
        )
        {
            Debug.Log(
                "Thumbnail obrigatória para um novo vídeo."
            );

            return;
        }


        StartCoroutine(
            AdminVideoService.Instance.UploadVideo(
                selectedVideoBytes,
                selectedThumbBytes,
                selectedAudioBytes,
                data,
                ClearForm
            )
        );
    }


    // =========================================================
    // EDIÇÃO
    // =========================================================

    public void EditVideo(
        int year,
        string id)
    {
        editing = true;

        editingYear = year;

        editingId = id;


        uploadButtonText.text =
            "Salvar Alterações";


        yearDropdown.gameObject.SetActive(
            false
        );


        StartCoroutine(
            AdminVideoService.Instance.GetVideo(
                year,
                id,
                LoadVideoData
            )
        );
    }


    private void LoadVideoData(
        VideoDetailResponse data)
    {
        titleInput.text =
            data.title;


        descriptionInput.text =
            data.description;


        authorInput.text =
            data.author;

        
        anualTheme.text = themeManager.GetTheme().title;

        LoadTechniques(
            data.techniques
        );


        Debug.Log(
            $"Editando vídeo {data.id}"
        );

// -----------------------------------------------------
// THUMBNAIL ATUAL
// -----------------------------------------------------

        if (
            !string.IsNullOrWhiteSpace(
                data.mediaBase64
            )
        )
        {
            currentThumbBytes =
                Convert.FromBase64String(
                    data.mediaBase64
                );

            ShowThumbnailPreview(
                currentThumbBytes
            );
        }
        else
        {
            currentThumbBytes = null;

            if (thumbnailPreview != null)
                thumbnailPreview.sprite = null;
        }


// -----------------------------------------------------
// ARQUIVO NOVO
// -----------------------------------------------------

        selectedThumbBytes = null;
        
        // -----------------------------------------------------
        // VÍDEO
        // -----------------------------------------------------

        selectedVideoBytes = null;
        
        if (videoFileInfo != null)
        {
            videoFileInfo.text =
                "Vídeo atual\n" +
                "Não será alterado";
        }
    }


    // =========================================================
    // TÉCNICAS
    // =========================================================

    private void LoadTechniques(
        List<string> loadedTechniques)
    {
        techniques.Clear();


        foreach (Transform child in techniquesContainer)
        {
            Destroy(child.gameObject);
        }


        if (loadedTechniques == null)
            return;


        foreach (string technique in loadedTechniques)
        {
            techniques.Add(
                technique
            );


            GameObject obj =
                Instantiate(
                    techniqueTagPrefab,
                    techniquesContainer
                );


            TechniqueTagUI tag =
                obj.GetComponent<TechniqueTagUI>();


            tag.Setup(
                technique,
                this
            );
        }
    }


    // =========================================================
    // DADOS
    // =========================================================

    private UploadFormData GetData()
    {
        UploadFormData data =
            new();


        data.type =
            AdminAssetType.Video;


        data.year =
            editing
                ? editingYear
                : int.Parse(
                    yearDropdown.options[
                        yearDropdown.value
                    ].text
                );


        data.title =
            titleInput.text;


        data.description =
            descriptionInput.text;


        data.author =
            authorInput.text;


        data.techniques =
            new List<string>(
                techniques
            );


        return data;
    }


    // =========================================================
    // VÍDEO
    // =========================================================

    public void SelectVideo()
    {
        FilePicker.Instance.PickVideo(
            LoadVideo
        );
    }

    public void SelectAudioDescription()
    {
        FilePicker.Instance.PickAudio(LoadAudioDescription);
    }

    private void LoadAudioDescription(string path)
    {
        selectedAudioBytes = File.ReadAllBytes(path);

        if (audioFileInfo != null)
            audioFileInfo.text = new FileInfo(path).Name;
    }


    private void LoadVideo(
        string path)
    {
        selectedVideoBytes =
            File.ReadAllBytes(path);


        FileInfo file =
            new(path);


        videoFileInfo.text =
            $"{file.Name}\n" +
            $"Tamanho: {FormatFileSize(file.Length)}";


        Debug.Log(
            $"Vídeo carregado: {path}"
        );
    }
    
    private string FormatFileSize(
        long bytes)
    {
        if (bytes < 1024)
            return $"{bytes} B";

        if (bytes < 1024 * 1024)
            return $"{bytes / 1024f:F1} KB";

        if (bytes < 1024 * 1024 * 1024)
            return $"{bytes / (1024f * 1024f):F1} MB";

        return $"{bytes / (1024f * 1024f * 1024f):F2} GB";
    }


    // =========================================================
    // THUMBNAIL
    // =========================================================

    public void SelectThumbnail()
    {
        FilePicker.Instance.PickImage(
            LoadThumbnail
        );
    }


    private void LoadThumbnail(
        string path)
    {
        selectedThumbBytes =
            File.ReadAllBytes(
                path
            );


        Debug.Log(
            $"Thumbnail carregada: {path}"
        );


        ShowThumbnailPreview(
            selectedThumbBytes
        );
    }


    // =========================================================
    // PREVIEW DA THUMBNAIL
    // =========================================================

    private void ShowThumbnailPreview(
        byte[] imageBytes)
    {
        if (
            imageBytes == null ||
            imageBytes.Length == 0
        )
            return;


        Texture2D texture =
            new Texture2D(
                2,
                2
            );


        if (
            !texture.LoadImage(
                imageBytes
            )
        )
        {
            Debug.LogError(
                "Não foi possível carregar o preview da thumbnail."
            );

            return;
        }


        thumbnailPreview.sprite =
            Sprite.Create(
                texture,
                new Rect(
                    0,
                    0,
                    texture.width,
                    texture.height
                ),
                new Vector2(
                    .5f,
                    .5f
                )
            );
    }
    
    // =========================================================
    // DELETE   
    // =========================================================
    
    public void DeleteVideo()
    {
        if (!editing)
        {
            Debug.LogWarning(
                "Nenhum vídeo está sendo editado."
            );

            return;
        }

        StartCoroutine(
            AdminVideoService.Instance.DeleteVideo(
                editingYear,
                editingId,
                ClearForm
            )
        );
    }


    // =========================================================
    // LIMPAR
    // =========================================================

    public void ClearForm()
    {
        titleInput.text = "";

        descriptionInput.text = "";

        authorInput.text = "";


        editing = false;

        editingId = "";

        editingYear = 0;


        uploadButtonText.text =
            "Enviar Vídeo";


        yearDropdown.gameObject.SetActive(
            true
        );

        
        anualTheme.text = "";

        techniques.Clear();


        foreach (Transform child in techniquesContainer)
        {
            Destroy(child.gameObject);
        }


        selectedVideoBytes = null;
        selectedAudioBytes = null;

        selectedThumbBytes = null;


        if (thumbnailPreview != null)
            thumbnailPreview.sprite = null;

        if (videoFileInfo != null)
            videoFileInfo.text = "";

        if (audioFileInfo != null)
            audioFileInfo.text = "";

        Debug.Log(
            "Formulário de vídeo limpo."
        );
    }
}
