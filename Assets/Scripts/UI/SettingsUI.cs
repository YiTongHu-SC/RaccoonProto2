using System;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Toggle AutoSavingToggle;
        [SerializeField] private Toggle AutoMuteToggle;

        private void Start()
        {
            Init();
        }

        public void SetAutoSaving()
        {
            GameData.Instance.SaveManager.SetAutoSaving(AutoSavingToggle.isOn);
        }

        public void SetAutoMute()
        {
            GameData.Instance.SaveManager.SetAutoMute(AutoMuteToggle.isOn);
        }

        private void Init()
        {
            AutoSavingToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsAutoSaving);
            AutoMuteToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsAutoMute);
        }
    }
}