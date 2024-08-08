using System;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GameStartUI : MonoBehaviour
    {
        [SerializeField] private GameObject Mask;
        [SerializeField] private GameObject Content;
        [SerializeField] private GameObject GameStart;
        [SerializeField] private GameObject GameContinue;
        [SerializeField] private TextMeshProUGUI VersionText;
        private bool IsOpenSetting { get; set; }

        private void Start()
        {
            GameData.Instance.GameManager.SetPauseGame(true);
            GameStart.SetActive(true);
            GameContinue.SetActive(false);
            EnableSettingContent(true);
            IsOpenSetting = true;
            VersionText.text = $"game_version_{Application.version}";
        }

        public void OnGameStart()
        {
            if (GameData.Instance.GameManager.CurrentState == GameState.Init)
            {
                Debug.Log("StartGame");
                IsOpenSetting = false;
                GameStart.SetActive(false);
                GameContinue.SetActive(true);
                EnableSettingContent(false);
                GameEvent.Instance.GameStartEvent.RaiseEvent();
            }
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

        public void EnableSettingContent(bool enable)
        {
            Mask.SetActive(enable);
            Content.SetActive(enable);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OpenSettings();
            }
        }

        public void OnExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}