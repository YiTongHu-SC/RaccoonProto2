using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace UI
{
    public class LocalizationDropDownUI : MonoBehaviour
    {
        public string FontTerm;
        public List<string> OptionTerms;
        private TMP_Dropdown _dropdown;

        private void Awake()
        {
            _dropdown = GetComponent<TMP_Dropdown>();
        }

        public void OnEnable()
        {
            LocalizationManager.OnLocalizeEvent += OnLocalize;
            OnLocalize();
        }

        public void OnDisable()
        {
            LocalizationManager.OnLocalizeEvent -= OnLocalize;
        }

        private void OnLocalize()
        {
            if (!enabled || gameObject == null || !gameObject.activeInHierarchy) return;
            if (string.IsNullOrEmpty(LocalizationManager.CurrentLanguage)) return;

            UpdateLocalization();
        }

        private void UpdateLocalization()
        {
            _dropdown.options.Clear();
            foreach (var optionTerm in OptionTerms)
            {
                var translation = LocalizationManager.GetTranslation(optionTerm);
                _dropdown.options.Add(new TMP_Dropdown.OptionData(translation));
            }

            _dropdown.RefreshShownValue();
            _dropdown.itemText.font = LocalizationManager.GetTranslatedObjectByTermName<TMP_FontAsset>(FontTerm);
            _dropdown.captionText.font = LocalizationManager.GetTranslatedObjectByTermName<TMP_FontAsset>(FontTerm);
        }
    }
}