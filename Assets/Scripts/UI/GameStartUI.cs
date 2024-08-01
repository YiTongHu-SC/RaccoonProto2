using System;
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
        }

        public void OnGameStart()
        {
            GameData.Instance.GameManager.SetPauseGame(false);
            Mask.SetActive(false);
            Content.SetActive(false);
        }
    }
}