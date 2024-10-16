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

        public void ContinueGame()
        {
            // TODO：加载存档
            Debug.Log("load save data");
            GameData.Instance.GameManager.ContinueGame();
            SetMainSocketsEnable(true);
        }

        public void ExitGame()
        {
            GameData.Instance.GameManager.ExitGame();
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