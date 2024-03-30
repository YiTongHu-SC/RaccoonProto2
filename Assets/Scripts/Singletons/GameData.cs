using Matrix;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        public InputManager InputManager { get; set; }

        public override void Init()
        {
        }

        public void RegisterInputManager(InputManager inputManager)
        {
            InputManager = inputManager;
        }
    }
}