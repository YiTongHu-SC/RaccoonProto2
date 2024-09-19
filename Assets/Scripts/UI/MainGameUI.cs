using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MainGameUI : MonoBehaviour, IGameUISocket
    {
        [SerializeField] private List<GameObject> MainSockets;

        public void StartGame()
        {
            GameData.Instance.GameManager.StartGame();
            SetMainSocketsEnable(true);
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void SetMainSocketsEnable(bool enable)
        {
            foreach (var socket in MainSockets)
            {
                socket.SetActive(enable);
            }
        }
    }
}