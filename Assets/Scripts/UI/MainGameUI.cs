using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MainGameUI : MonoBehaviour, IGameUISocket
    {
        [SerializeField] private GameObject MainSocket;

        public void StartGame()
        {
            GameData.Instance.GameManager.StartGame();
            MainSocket.SetActive(true);
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void SetSocketEnable(bool enable)
        {
            MainSocket.SetActive(enable);
        }
    }
}