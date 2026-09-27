using TMPro;
using UnityEngine;

public class TechniqueDisplayUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text text;

    public void Setup(string technique)
    {
        text.text = technique;
    }
}