using System.Collections.Generic;
using Lean.Pool;
using Matrix;
using Matrix.Tools;
using MatrixTools;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Character HeroGo { get; set; }
        public InputManager InputManager { get; set; }
        public List<Pawn> Pawns { get; set; }
        public GameCoord GameCoord { get; private set; }
        public WorkShow WorkShowGo { get; private set; }
        public Work WorkGo { get; private set; }
        public Transform WorldSocket { get; set; }

        public override void Init()
        {
            LoadData();
            Pawns = new List<Pawn>();
            GameCoord = new GameCoord(GameConfig.Instance.CoordScale);
            GameCoord.InitCells(GameConfig.Instance.CoordH, GameConfig.Instance.CoordV);
            Int2Coordinate.SetScale(GameConfig.Instance.CoordScale, GameConfig.Instance.CoordH, GameConfig.Instance.CoordV);
        }

        private void LoadData()
        {
            HeroGo = Resources.Load<Character>("Prefab/Hero");
            WorkShowGo = Resources.Load<WorkShow>("Prefab/WorkShow");
            WorkGo = Resources.Load<Work>("Prefab/Work");
        }

        public Character SpawnHero(Transform socket)
        {
            var hero = LeanPool.Spawn(HeroGo, socket.position, socket.rotation);
            Pawns.Add(hero);
            return hero;
        }

        public void Tick(float deltaTime)
        {
            foreach (var pawn in Pawns)
            {
                pawn.Tick(deltaTime);
            }
        }

        public void FixedTick(float deltaTime)
        {
            foreach (var pawn in Pawns)
            {
                pawn.FixedTick(deltaTime);
            }
        }

        public Work SpawnWork()
        {
            var work = LeanPool.Spawn(WorkGo, WorldSocket);
            return work;
        }
    }
}