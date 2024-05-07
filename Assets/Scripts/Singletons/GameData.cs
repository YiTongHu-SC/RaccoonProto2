using Core;
using Lean.Pool;
using Matrix;
using Matrix.Tools;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Hero HeroGo { get; set; }
        public InputManager InputManager { get; set; }

        public override void Init()
        {
            LoadData();
        }

        private void LoadData()
        {
            HeroGo = Resources.Load<Hero>("Prefab/Hero");
        }

        public Hero SpawnHero(Transform socket)
        {
            return LeanPool.Spawn(HeroGo, socket.position, socket.rotation);
        }
    }
}