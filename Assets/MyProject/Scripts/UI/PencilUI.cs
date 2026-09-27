using System;
using System.Collections;
using TMPro;
using UnityEngine;

    public class PencilUI : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown yearDropdown;
        [SerializeField] private TMP_Text anualTheme;

        private IEnumerator Start()
        {
            Cursor.lockState = CursorLockMode.None;
            
            yield return StartCoroutine(ThemeManager.Instance.LoadJSON());
            
            UpdateThemeUI();

            SetYear();
        }

        public void SetYear()
        {
            if (yearDropdown != null)
            {
                int year = int.Parse(yearDropdown.options[yearDropdown.value].text);
                ThemeManager.Instance.year = year;
                UpdateThemeUI();
            }
        }
        
        public void UpdateThemeUI()
        {
        
            yearDropdown.captionText.text = $"{ThemeManager.Instance.year}";
            ThemeData currentTheme = ThemeManager.Instance.GetTheme();
            if(currentTheme != null)
            {
                anualTheme.text = $"Tema | {currentTheme.title}";
            }
        }
    }
