

using TMPro;
using UnityEngine;

public class TechniqueTagUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;

    private string technique;
    private ITechniqueOwner owner;

    public void Setup(
        string value,
        ITechniqueOwner owner)
    {
        technique = value;
        this.owner = owner;

        text.text = value;
    }

    public void Remove()
    {
        owner.RemoveTechnique(technique);

        Destroy(gameObject);
    }
}

public interface ITechniqueOwner
{
    void RemoveTechnique(string technique);
}