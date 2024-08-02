using System;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class GameStartUI : MonoBehaviour
    {
        [SerializeField] private GameObject Mask;
        [SerializeField] private GameObject Content;

        private void Start()
        {
            GameData.Instance.GameManager.SetPauseGame(true);
            GameData.Instance.SoundManager.PlayBg(SoundManager.BgType.Main);
        }

        public void OnGameStart()
        {
            if (GameData.Instance.GameManager.CurrentState == GameState.Init)
            {
                GameData.Instance.GameManager.SetPauseGame(false);
                GameData.Instance.GameManager.StartGame();
                Mask.SetActive(false);
                Content.SetActive(false);
                Debug.Log("StartGame");
                GameData.Instance.SoundManager.PlayBg(SoundManager.BgType.Play);
            }
        }
    }
}