using UnityEditor;
using UnityEngine;

namespace Raccoon.Editor
{
    public static class StartGameEditor
    {
        [MenuItem("GameDebug/StartGame")]
        public static void StartGame()
        {
            Debug.Log("Start Game");
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            EditorApplication.EnterPlaymode();
        }

        [MenuItem("GameDebug/ClearPlayerPrefs", false, 2)]
        public static void ClearPlayerPrefs()
        {
            // 清除存档
            Debug.Log("PlayerPrefs Clear");
            PlayerPrefs.DeleteAll();
        }
    }
}