using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class HelpUI : MonoBehaviour
    {
        [SerializeField] private GameObject PanelBg;
        [SerializeField] private GameObject PanelSurface;
        [SerializeField] private GameObject Content;
        private GameStartUI _gameStartUI;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _gameStartUI = GetComponentInParent<GameStartUI>();
        }

        private void Start()
        {
            SetHelpEnable(false);
        }

        public void TriggerButton()
        {
            SetHelpEnable(!IsOpen);
        }

        private void SetHelpEnable(bool enable)
        {
            IsOpen = enable;
            Content.SetActive(enable);
            PanelBg.SetActive(enable);
            PanelSurface.SetActive(enable);
            _gameStartUI.EnableSettingContent(!enable);
        }
    }
}