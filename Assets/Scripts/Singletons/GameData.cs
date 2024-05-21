using System.Collections.Generic;
using Lean.Pool;
using Matrix;
using Matrix.Tools;
using MatrixTools;
using Raccoon.Core;
using UnityEngine;
using Raccoon.Grid;
using UI;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Character HeroGo { get; set; }
        public InputManager InputManager { get; set; }
        public List<Pawn> Pawns { get; set; }
        public GridWorkManager GridWorkManager { get; private set; }
        public HexGrid GameGrid { get; private set; }
        public WorkShow WorkShowGo { get; private set; }
        public Work WorkGo { get; private set; }
        public Transform WorldSocket { get; set; }
        public ItemDataManager ItemDataManager { get; private set; }
        public BuildingItemIcon BuildingItemIconGo { get; private set; }
        public Dictionary<int, int> AllItemNum { get; private set; }
        public HexShow HexShowGo { get; private set; }
        public GameManager GameManager { get; set; }
        public bool InitHexMapSuccess { get; set; }
        public ResItemIcon ResItemIconGo { get; private set; }
        public HexCell CellPrefab { get; set; }
        public int Coins { get; private set; }

        public override void Init()
        {
            InitHexMapSuccess = false;
            LoadData();
            Pawns = new List<Pawn>();
            GridWorkManager = new GridWorkManager();
            ItemDataManager = new ItemDataManager();
            ItemDataManager.Init();
            AllItemNum = new Dictionary<int, int>();
            foreach (var itemID in ItemDataManager.BuildingIDs)
            {
                AllItemNum.Add(itemID, 0);
            }

            foreach (var itemID in ItemDataManager.ResIDs)
            {
                AllItemNum.Add(itemID, 0);
            }

            Coins = 0;
        }

        private void LoadData()
        {
            HeroGo = Resources.Load<Character>("Prefab/Hero");
            WorkShowGo = Resources.Load<WorkShow>("Prefab/WorkShow");
            WorkGo = Resources.Load<Work>("Prefab/Work");
            BuildingItemIconGo = Resources.Load<BuildingItemIcon>("Prefab/BuildingItemIcon");
            ResItemIconGo = Resources.Load<ResItemIcon>("Prefab/ResItemIcon");
            HexShowGo = Resources.Load<HexShow>("Prefab/HexShow");
            CellPrefab = Resources.Load<HexCell>("Prefab/HexCell");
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

        public void SetGameGrid(HexGrid hexGrid)
        {
            GameGrid = hexGrid;
            GridWorkManager.Init();

            foreach (var cell in GridWorkManager.CellWorks.Keys)
            {
                GridWorkManager.CellWorks[cell].HexShow = SpawnHexShow();
                GridWorkManager.CellWorks[cell].HexShow.SetHexState(HexCellState.Locked);
                GridWorkManager.CellWorks[cell].HexShow.SetPosition(cell.Coordinates);
            }

            InitHexMapSuccess = true;
        }

        public Work SpawnWork(Work workGo)
        {
            var work = LeanPool.Spawn(workGo, WorldSocket);
            return work;
        }

        public void GetRandomItem()
        {
            var r = Random.value;
            foreach (var itemId in ItemDataManager.BuildingIDs)
            {
                if (r < ItemDataManager.ItemWeights[itemId])
                {
                    Debug.Log($"GetRandomItem: {itemId}");
                    AddItem(itemId, 1);
                    return;
                }
            }

            Debug.Log($"GetRandomItem: {ItemDataManager.BuildingIDs[-1]}");
            AddItem(ItemDataManager.BuildingIDs[-1], 1);
        }

        public BuildingItemIcon SpawnBuildingItemIcon(Transform socket)
        {
            return LeanPool.Spawn(BuildingItemIconGo, socket, false);
        }

        public ResItemIcon SpawnResItemIcon(Transform socket)
        {
            return LeanPool.Spawn(ResItemIconGo, socket, false);
        }

        public HexShow SpawnHexShow()
        {
            var hexShow = LeanPool.Spawn(HexShowGo);
            return hexShow;
        }

        public void AddItem(int itemId, int num)
        {
            AllItemNum[itemId] += 1;
        }

        public void SellItem(int selectItemId)
        {
            var currentNum = AllItemNum[selectItemId];
            AllItemNum[selectItemId] -= 1;
            AllItemNum[selectItemId] = Mathf.Max(AllItemNum[selectItemId], 0);
            var resNum = AllItemNum[selectItemId];
            var sellNum = currentNum - resNum;
            var price = ItemDataManager.GetItemPrice(selectItemId);
            AddCoins(sellNum * ItemDataManager.GetItemPrice(selectItemId));
        }

        private void AddCoins(int num)
        {
            Coins += num;
            Coins = Mathf.Max(Coins, 0);
        }
    }
}