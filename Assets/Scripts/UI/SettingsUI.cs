using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Toggle AutoSavingToggle;
        [SerializeField] private Toggle AutoMuteToggle;
        [SerializeField] private Toggle ZenModeToggle;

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

        public void SetZenMode()
        {
            GameData.Instance.SaveManager.SetZenMode(ZenModeToggle.isOn);
        }

        private void Init()
        {
            AutoSavingToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsAutoSaving);
            AutoMuteToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsAutoMute);
            ZenModeToggle.SetIsOnWithoutNotify(GameData.Instance.SaveManager.IsZenMode);
        }
    }
}