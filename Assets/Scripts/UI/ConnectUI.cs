using System;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ConnectUI : MonoBehaviour
    {
        [SerializeField] private GameObject Content;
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
                    SetEnable(true);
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
    }
}