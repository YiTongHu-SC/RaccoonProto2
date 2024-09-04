using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MainGameUI : MonoBehaviour
    {
        public void StartGame()
        {
            GameData.Instance.GameManager.StartGame();
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}