using TMPro;
using UnityEngine;


public class TechniqueTagUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;


    private string technique;


    private AdminUploadForm form;



    public void Setup(
        string value,
        AdminUploadForm owner)
    {
        technique = value;
        form = owner;

        text.text = value;
    }



    public void Remove()
    {
        form.RemoveTechnique(technique);

        Destroy(gameObject);
    }
}