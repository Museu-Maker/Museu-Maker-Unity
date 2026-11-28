using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdminArtForm : MonoBehaviour, ITechniqueOwner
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

    [Header("Preview")]

    [SerializeField]
    private Image preview;

    [SerializeField]
    private TMP_Text rotationText;
    private int rotationAngle = 0;
    private bool imageModified;
    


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

    private byte[] selectedImageBytes;
    private byte[] selectedAudioBytes;
    private byte[] currentImageBytes;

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
        UploadFormData data = GetData();

        byte[] imageToUpload =
            GetRotatedImageBytes();


        // =====================================================
        // UPDATE
        // =====================================================

        if (editing)
        {
            StartCoroutine(
                AdminArtService.Instance.UpdateArt(
                    editingYear,
                    editingId,
                    imageToUpload,
                    selectedAudioBytes,
                    data,
                    ClearForm
                )
            );

            return;
        }


        // =====================================================
        // NOVA OBRA
        // =====================================================

        if (
            imageToUpload == null ||
            imageToUpload.Length == 0
        )
        {
            Debug.Log(
                "Imagem obrigatória para uma nova obra."
            );

            return;
        }


        StartCoroutine(
            AdminArtService.Instance.UploadArt(
                imageToUpload,
                selectedAudioBytes,
                data,
                ClearForm
            )
        );
    }
    
    
    // =========================================================
    // EDIÇÃO
    // =========================================================

    public void EditArt(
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
            AdminArtService.Instance.GetArt(
                year,
                id,
                LoadArtData
            )
        );
    }


    private void LoadArtData(
        ArtDetailResponse data)
    {
        titleInput.text =
            data.title;

        descriptionInput.text =
            data.description;

        authorInput.text =
            data.author;


        int yearIndex =
            yearDropdown.options.FindIndex(
                option =>
                    option.text ==
                    data.year.ToString()
            );

        if (yearIndex >= 0)
        {
            yearDropdown.value =
                yearIndex;
        }

        anualTheme.text = themeManager.GetTheme().title;

        LoadTechniques(
            data.techniques
        );


        // =====================================================
        // IMAGEM
        // =====================================================

        currentImageBytes = null;
        selectedImageBytes = null;

        rotationAngle = 0;
        imageModified = false;

        if (!string.IsNullOrWhiteSpace(data.mediaBase64))
        {
            try
            {
                currentImageBytes =
                    Convert.FromBase64String(
                        data.mediaBase64
                    );

                ShowPreview(
                    currentImageBytes
                );

                UpdateRotationText();
            }
            catch (FormatException e)
            {
                Debug.LogWarning(
                    $"A obra {data.id} possui uma imagem inválida: {e.Message}"
                );

                currentImageBytes = null;

                if (preview != null)
                {
                    preview.sprite = null;
                    preview.rectTransform.localEulerAngles =
                        Vector3.zero;
                }
            }
        }
        else
        {
            Debug.Log(
                $"A obra {data.id} não possui imagem."
            );

            if (preview != null)
            {
                preview.sprite = null;
                preview.rectTransform.localEulerAngles =
                    Vector3.zero;
            }
        }


        Debug.Log(
            $"Editando obra {data.id}"
        );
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
            AdminAssetType.Art;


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
    // ARQUIVO
    // =========================================================

    public void SelectImage()
    {
        FilePicker.Instance.PickImage(
            LoadImage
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


    private void LoadImage(string path)
    {
        selectedImageBytes =
            File.ReadAllBytes(path);

        rotationAngle = 0;
        imageModified = true;

        ShowPreview(
            selectedImageBytes
        );

        UpdateRotationText();
    }


    // =========================================================
    // PREVIEW
    // =========================================================

    private void ShowPreview(byte[] imageBytes)
    {
        if (
            imageBytes == null ||
            imageBytes.Length == 0
        )
            return;

        Texture2D texture =
            new Texture2D(2, 2);

        if (!texture.LoadImage(imageBytes))
        {
            Debug.LogError(
                "Não foi possível carregar o preview."
            );

            return;
        }

        preview.sprite =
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

        UpdatePreviewRotation();
    }
    
    
    public void RotateImage()
    {
        rotationAngle += 90;

        if (rotationAngle >= 360)
            rotationAngle = 0;

        imageModified = true;

        UpdatePreviewRotation();
        UpdateRotationText();
    }
    
    private void UpdateRotationText()
    {
        if (rotationText != null)
            rotationText.text = $"{rotationAngle}°";
    }
    
    private void UpdatePreviewRotation()
    {
        if (preview == null)
            return;

        preview.rectTransform.localEulerAngles =
            new Vector3(
                0,
                0,
                -rotationAngle
            );
    }
    
    private byte[] GetRotatedImageBytes()
{

    if (!imageModified)
    {
        return null;
    }

    byte[] sourceBytes =
        selectedImageBytes != null &&
        selectedImageBytes.Length > 0
            ? selectedImageBytes
            : currentImageBytes;

    if (
        sourceBytes == null ||
        sourceBytes.Length == 0
    )
    {
        return null;
    }

    if (rotationAngle == 0)
    {
        return sourceBytes;
    }

    Texture2D original =
        new Texture2D(2, 2);

    if (!original.LoadImage(sourceBytes))
    {
        Debug.LogError(
            "Não foi possível carregar a imagem para rotação."
        );

        Destroy(original);

        return null;
    }

    Texture2D rotated =
        RotateTexture(
            original,
            rotationAngle
        );

    byte[] bytes =
        rotated.EncodeToJPG(90);

    Destroy(original);
    Destroy(rotated);


    return bytes;
}
    
    private Texture2D RotateTexture(
        Texture2D source,
        int angle
    )
    {
        int width = source.width;
        int height = source.height;

        Texture2D rotated;

        if (angle == 90 || angle == 270)
        {
            rotated = new Texture2D(
                height,
                width,
                TextureFormat.RGBA32,
                false
            );
        }
        else
        {
            rotated = new Texture2D(
                width,
                height,
                TextureFormat.RGBA32,
                false
            );
        }

        Color32[] sourcePixels =
            source.GetPixels32();

        Color32[] rotatedPixels =
            new Color32[
                rotated.width *
                rotated.height
            ];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color32 pixel =
                    sourcePixels[
                        y * width + x
                    ];

                int newX;
                int newY;

                switch (angle)
                {
                    case 90:

                        newX = height - 1 - y;
                        newY = x;

                        break;

                    case 180:

                        newX = width - 1 - x;
                        newY = height - 1 - y;

                        break;

                    case 270:

                        newX = y;
                        newY = width - 1 - x;

                        break;

                    default:

                        newX = x;
                        newY = y;

                        break;
                }

                rotatedPixels[
                    newY * rotated.width + newX
                ] = pixel;
            }
        }

        rotated.SetPixels32(rotatedPixels);
        rotated.Apply();

        return rotated;
    }


    
    // =========================================================
    // DELETE
    // =========================================================
    
    public void DeleteArt()
    {
        if (!editing)
        {
            Debug.LogWarning(
                "Nenhuma obra está sendo editada."
            );

            return;
        }

        StartCoroutine(
            AdminArtService.Instance.DeleteArt(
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
            "Enviar Obra";

        yearDropdown.gameObject.SetActive(true);

        anualTheme.text = "";

        techniques.Clear();

        foreach (Transform child in techniquesContainer)
        {
            Destroy(child.gameObject);
        }

        selectedImageBytes = null;
        selectedAudioBytes = null;

        if (audioFileInfo != null)
            audioFileInfo.text = "";

        currentImageBytes = null;

        rotationAngle = 0;

        if (preview != null)
        {
            preview.sprite = null;

            preview.rectTransform.localEulerAngles =
                Vector3.zero;
        }

        if (rotationText != null)
        {
            rotationText.text = "0°";
        }
    }
}
