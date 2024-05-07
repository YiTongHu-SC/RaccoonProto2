using Lean.Pool;
using Matrix;
using Matrix.Tools;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Character HeroGo { get; set; }
        public InputManager InputManager { get; set; }

        public override void Init()
        {
            LoadData();
        }

        private void LoadData()
        {
            HeroGo = Resources.Load<Character>("Prefab/Hero");
        }

        public Character SpawnHero(Transform socket)
        {
            return LeanPool.Spawn(HeroGo, socket.position, socket.rotation);
        }
    }
}