using System;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ConnectUI : MonoBehaviour
    {
        [SerializeField] private GameObject Content;
        [SerializeField] private Toggle ToggleAutoOpen;
        private IGameUISocket _mainGameUI;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _mainGameUI = GetComponentInParent<MainGameUI>();
        }

        private void Start()
        {
            switch (GameConfig.Instance.GameVersion)
            {
                case GameVersion.Demo:
                    var isAutoOpenConnect =
                        GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.IsAutoOpenConnect, true);
                    ToggleAutoOpen.SetIsOnWithoutNotify(!isAutoOpenConnect);
                    SetEnable(isAutoOpenConnect);
                    break;
                case GameVersion.Release:
                    SetEnable(false);
                    break;
            }
        }

        public void OnTriggerButton()
        {
            SetEnable(!IsOpen);
        }

        private void SetEnable(bool enable)
        {
            IsOpen = enable;
            Content.SetActive(IsOpen);
            _mainGameUI.SetMainSocketsEnable(!IsOpen);
        }

        public void OnToggle()
        {
            bool isAutoOpen = !ToggleAutoOpen.isOn;
            GameData.Instance.SaveManager.Save<bool>(RaccoonSaveData.IsAutoOpenConnect, isAutoOpen);
        }
    }
}