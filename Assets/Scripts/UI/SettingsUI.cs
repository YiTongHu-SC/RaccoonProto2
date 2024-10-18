using System;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Toggle AutoSavingToggle;

        private void Start()
        {
            Init();
        }

        public void SetAutoSaving()
        {
            GameData.Instance.SaveManager.SetAutoSaving(AutoSavingToggle.isOn);
        }

        private void Init()
        {
            AutoSavingToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsAutoSaving);
        }
    }
}