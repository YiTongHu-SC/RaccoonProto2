using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MainGameUI : MonoBehaviour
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

        public void EnableMain(bool enable)
        {
            MainSocket.SetActive(enable);
        }
    }
}