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
            Mask.SetActive(true);
            Content.SetActive(true);
        }

        public void OnGameStart()
        {
            if (GameData.Instance.GameManager.CurrentState == GameState.Init)
            {
                Debug.Log("StartGame");
                Mask.SetActive(false);
                Content.SetActive(false);
                GameEvent.Instance.GameStartEvent.RaiseEvent();
                GameData.Instance.SoundManager.PlayBg(SoundManager.BgType.Play);
            }
        }
    }
}