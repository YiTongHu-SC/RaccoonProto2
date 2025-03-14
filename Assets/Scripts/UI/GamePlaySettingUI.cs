using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GamePlaySettingUI : MonoBehaviour
    {
        [SerializeField] private GameObject Mask;
        [SerializeField] private GameObject Content;
        [SerializeField] private GameObject GameContinue;
        private bool IsOpenSetting { get; set; }

        private void Start()
        {
            GameData.Instance.GameManager.SetPauseGame(true);
            IsOpenSetting = false;
            EnableSettingContent(IsOpenSetting);
        }

        public void OpenSettings()
        {
            if (IsOpenSetting) return;
            IsOpenSetting = true;
            GameData.Instance.GameManager.SetPauseGame(true);
            EnableSettingContent(true);
        }

        public void Continue()
        {
            IsOpenSetting = false;
            GameData.Instance.GameManager.SetPauseGame(false);
            EnableSettingContent(false);
        }

        private void EnableSettingContent(bool enable)
        {
            Mask.SetActive(enable);
            Content.SetActive(enable);
            GameData.Instance.GameUI.SetMainSocketsEnable(!enable);
        }

        public void OnReturnMain()
        {
            GameData.Instance.GameManager.ReturnMain();
        }

        private void OnEnable()
        {
            GameEvent.Instance.EscEvent.EventRaised += OpenSettings;
        }

        private void OnDisable()
        {
            GameEvent.Instance.EscEvent.EventRaised -= OpenSettings;
        }
    }
}