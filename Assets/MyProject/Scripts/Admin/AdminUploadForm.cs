using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.IO;
using UnityEngine.UI;


public class AdminUploadForm : MonoBehaviour
{

    [Header("Campos")]

    [SerializeField]
    private TMP_Dropdown yearDropdown;


    [SerializeField]
    private TMP_Dropdown typeDropdown;


    [SerializeField]
    private TMP_InputField titleInput;


    [SerializeField]
    private TMP_InputField descriptionInput;


    [SerializeField]
    private TMP_InputField authorInput;
    
    [SerializeField]
    private Image preview;
    

    [Header("Techniques")]

    [SerializeField]
    private TMP_Dropdown techniqueDropdown;


    [SerializeField]
    private Transform techniquesContainer;


    [SerializeField]
    private GameObject techniqueTagPrefab;


    private List<string> techniques = new();
    private byte[] selectedFileBytes;
    
    private bool editing;
    
    private string editingId;
    
    private int editingYear;
    
    [SerializeField]
    private TMP_Text uploadButtonText;
    
    public void AddTechnique()
    {
        string selected =
            techniqueDropdown.options[
                techniqueDropdown.value
            ].text;


        if(techniques.Contains(selected))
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
    public void Upload()
    {
        UploadFormData data =
            GetData();


        if(editing)
        {
            StartCoroutine(
                AdminUploadService.Instance.UpdateArt(
                    editingYear,
                    editingId,
                    selectedFileBytes,
                    data
                )
            );
        }
        else
        {
            if(selectedFileBytes == null)
            {
                Debug.Log("Arquivo vazio");
                return;
            }


            StartCoroutine(
                AdminUploadService.Instance.Upload(
                    selectedFileBytes,
                    data,
                    ClearForm
                )
            );
        }
    }
    
    public void EditArt(
        int year,
        string id)
    {
        editing = true;
        uploadButtonText.text = "Salvar Alterações";
        
        

        yearDropdown.gameObject.SetActive(false);
        typeDropdown.gameObject.SetActive(false);
        
        editingYear = year;

        editingId = id;


        StartCoroutine(
            AdminUploadService.Instance.GetArt(
                year,
                id,
                LoadArtData
            )
        );
    }
    
    private void LoadArtData(
        AssetDetailResponse data)
    {
        titleInput.text =
            data.title;


        descriptionInput.text =
            data.description;


        authorInput.text =
            data.author;


        yearDropdown.value =
            yearDropdown.options.FindIndex(
                x => x.text == data.year.ToString()
            );



        techniques.Clear();


        foreach(string technique in data.techniques)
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


        Debug.Log(
            $"Editando {data.id}"
        );
    }
    
    private void ClearForm()
    {
        titleInput.text = "";
        descriptionInput.text = "";
        authorInput.text = "";
        editing = false;
        editingId = "";
        uploadButtonText.text = "Enviar Obra";

        yearDropdown.gameObject.SetActive(true);
        typeDropdown.gameObject.SetActive(true);
        techniques.Clear();


        foreach(Transform child in techniquesContainer)
        {
            Destroy(child.gameObject);
        }


        selectedFileBytes = null;


        if(preview != null)
            preview.sprite = null;


        Debug.Log("Formulário limpo.");
    }

    public void RemoveTechnique(string technique)
    {
        techniques.Remove(technique);
    }

    public UploadFormData GetData()
    {
        UploadFormData data =
            new UploadFormData();


        if(editing)
        {
            data.year = editingYear;
        }
        else
        {
            data.year =
                int.Parse(
                    yearDropdown.options[
                        yearDropdown.value
                    ].text
                );
        }


        data.type =
            (UploadType)
            typeDropdown.value;


        data.title =
            titleInput.text;


        data.description =
            descriptionInput.text;


        data.author =
            authorInput.text;


        data.techniques =
            techniques;


        return data;
    }
    
    public void SelectFile()
    {
        UploadType type =
            (UploadType)typeDropdown.value;


        if(type == UploadType.Art)
        {
            FilePicker.Instance.PickImage(
                LoadFile
            );
        }
        else
        {
            FilePicker.Instance.PickVideo(
                LoadFile
            );
        }
    }
    
    private void LoadFile(string path)
    {
        selectedFileBytes =
            File.ReadAllBytes(path);


        Debug.Log(
            $"Arquivo carregado: {path}"
        );


        ShowPreview();
    }
    
    private void ShowPreview()
    {
        if(
            (UploadType)typeDropdown.value 
            != UploadType.Art
        )
            return;


        Texture2D texture =
            new Texture2D(2,2);


        texture.LoadImage(selectedFileBytes);   


        preview.sprite =
            Sprite.Create(
                texture,
                new Rect(
                    0,
                    0,
                    texture.width,
                    texture.height
                ),
                new Vector2(.5f,.5f)
            );
    }
}