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
        private GamePlaySettingUI _gamePlaySettingUI;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _gamePlaySettingUI = GetComponentInParent<GamePlaySettingUI>();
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
            _gamePlaySettingUI.EnableSettingContent(!enable);
        }
    }
}