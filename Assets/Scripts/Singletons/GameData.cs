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
        private Character HeroPrefab { get; set; }
        public WorkShow WorkShowPrefab { get; private set; }
        public Building BuildingPrefab { get; private set; }
        public BuildingItemIcon BuildingItemIconPrefab { get; private set; }
        public HexShow HexShowPrefab { get; private set; }
        public ResItemIcon ResItemIconPrefab { get; private set; }
        public HexCell CellPrefab { get; set; }
        public HexGrid GameGrid { get; private set; }
        public GameManager GameManager { get; set; }
        public InputManager InputManager { get; set; }
        public BuildingDataManager BuildingDataManager { get; private set; }
        public ItemDataManager ItemDataManager { get; private set; }
        public Dictionary<int, int> AllItemNum { get; private set; }
        private List<Pawn> Pawns { get; set; }
        public int Coins { get; private set; }
        public bool InitHexMapSuccess { get; set; }
        public Transform WorldSocket { get; set; }

        public override void Init()
        {
            InitHexMapSuccess = false;
            LoadData();
            Pawns = new List<Pawn>();
            BuildingDataManager = new BuildingDataManager();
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
            HeroPrefab = Resources.Load<Character>("Prefab/Hero");
            WorkShowPrefab = Resources.Load<WorkShow>("Prefab/WorkShow");
            BuildingPrefab = Resources.Load<Building>("Prefab/Work");
            BuildingItemIconPrefab = Resources.Load<BuildingItemIcon>("Prefab/BuildingItemIcon");
            ResItemIconPrefab = Resources.Load<ResItemIcon>("Prefab/ResItemIcon");
            HexShowPrefab = Resources.Load<HexShow>("Prefab/HexShow");
            CellPrefab = Resources.Load<HexCell>("Prefab/HexCell");
        }

        public Character SpawnHero(Transform socket)
        {
            var hero = LeanPool.Spawn(HeroPrefab, socket.position, socket.rotation);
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

        public Building SpawnWork()
        {
            var work = LeanPool.Spawn(BuildingPrefab, WorldSocket);
            return work;
        }

        public void SetGameGrid(HexGrid hexGrid)
        {
            GameGrid = hexGrid;
            BuildingDataManager.Init();

            // foreach (var cell in BuildingDataManager.Buildings.Keys)
            // {
            //     BuildingDataManager.Buildings[cell].HexShow = SpawnHexShow();
            //     BuildingDataManager.Buildings[cell].HexShow.SetHexState(HexCellState.Locked);
            //     BuildingDataManager.Buildings[cell].HexShow.SetPosition(cell.Coordinates);
            // }

            InitHexMapSuccess = true;
        }

        public Building SpawnWork(Building buildingGo)
        {
            var work = LeanPool.Spawn(buildingGo, WorldSocket);
            return work;
        }

        public void GetRandomItem()
        {
            var r = Random.value;
            foreach (var itemId in ItemDataManager.BuildingIDs)
            {
                if (r < ItemDataManager.BuildingWeights[itemId])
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
            return LeanPool.Spawn(BuildingItemIconPrefab, socket, false);
        }

        public ResItemIcon SpawnResItemIcon(Transform socket)
        {
            return LeanPool.Spawn(ResItemIconPrefab, socket, false);
        }

        public HexShow SpawnHexShow()
        {
            var hexShow = LeanPool.Spawn(HexShowPrefab);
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