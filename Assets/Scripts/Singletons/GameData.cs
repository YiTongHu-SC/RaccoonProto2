using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Matrix.Tools;
using Raccoon.Core;
using Raccoon.Grid;
using UnityEngine;
using UI;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Character HeroPrefab { get; set; }
        private Crop CropPrefab { get; set; }
        public Placeable PlaceablePrefab { get; private set; }
        public HexCellArea HexCellAreaPrefab { get; private set; }
        public ItemIcon BuildingIconPrefab { get; private set; }
        public ItemIcon CropIconPrefab { get; private set; }
        public ItemIcon LandIconPrefab { get; private set; }
        public HexCell CellPrefab { get; set; }
        public HexGrid GameGrid { get; private set; }
        public GameManager GameManager { get; set; }
        public InputManager InputManager { get; set; }
        public BuildingDataManager BuildingDataManager { get; private set; }
        public ItemDataManager ItemDataManager { get; private set; }
        public Dictionary<int, int> AllItemNum { get; private set; }
        private List<Pawn> Pawns { get; set; }
        public int Exp { get; private set; }
        public int Coins { get; private set; }
        public bool InitHexMapSuccess { get; set; }
        public Transform WorldSocket { get; set; }
        public List<HexCell> Cells { get; private set; }
        private int Height { get; set; }
        private int Width { get; set; }
        public CardUI CardUIPrefab { get; private set; }
        public CardUI CardPackPrefab { get; private set; }
        public List<Vector2Int> NeighbourVec { get; private set; }
        public CameraController CameraController { get; private set; }
        public TipUI TipUIPrefab { get; private set; }
        public AddCoinsUI AddCoinsPrefab { get; private set; }
        public ItemType CurrentPlace { get; private set; }
        public GameUI GameUI { get; private set; }
        public PlayerInput GamePlayerInput { get; private set; }
        public CellPermitShow CellPermitShowPrefab { get; private set; }
        public Shop GameShop { get; private set; }
        public TaskManager TaskManager { get; private set; }
        public GameProcessManager GameProcessManager { get; private set; }

        public GameData(int width)
        {
            Width = width;
        }

        public override void Init()
        {
            NeighbourVec = new List<Vector2Int>
            {
                new Vector2Int(0, 1),
                new Vector2Int(-1, 1),
                new Vector2Int(-1, 0),
                new Vector2Int(0, -1),
                new Vector2Int(1, -1),
                new Vector2Int(1, 0)
            };
            LoadData();
            InitHexMapSuccess = false;
            Cells = new List<HexCell>();
            Pawns = new List<Pawn>();
            BuildingDataManager = new BuildingDataManager();
            ItemDataManager = new ItemDataManager();
            GameProcessManager = new GameProcessManager();
            ItemDataManager.Init();
            GameProcessManager.Init();
            InitItemNums();
            Coins = GameConfig.Instance.InitCoins;
            Exp = GameConfig.Instance.InitExp;
            CurrentPlace = ItemType.None;
        }

        private void InitItemNums()
        {
            AllItemNum = new Dictionary<int, int>();
            foreach (var itemID in ItemDataManager.BuildingIDs)
            {
                AllItemNum.Add(itemID, 0);
            }

            foreach (var itemID in ItemDataManager.CropIDs)
            {
                AllItemNum.Add(itemID, 0);
            }

            foreach (var itemID in ItemDataManager.LandIDs)
            {
                AllItemNum.Add(itemID, 0);
            }
        }

        private void LoadData()
        {
            HeroPrefab = Resources.Load<Character>("Prefab/Hero");
            CropPrefab = Resources.Load<Crop>("Prefab/Crop");
            PlaceablePrefab = Resources.Load<Placeable>("Prefab/Work");
            CropIconPrefab = Resources.Load<ItemIcon>("Prefab/CropIcon");
            LandIconPrefab = Resources.Load<ItemIcon>("Prefab/LandIcon");
            BuildingIconPrefab = Resources.Load<ItemIcon>("Prefab/BuildingIcon");
            HexCellAreaPrefab = Resources.Load<HexCellArea>("Prefab/HexCellArea");
            CellPrefab = Resources.Load<HexCell>("Prefab/HexCell");
            CardUIPrefab = Resources.Load<CardUI>("Prefab/CardUIPrefab");
            CardPackPrefab = Resources.Load<CardUI>("Prefab/CardPackPrefab");
            TipUIPrefab = Resources.Load<TipUI>("Prefab/TipUI");
            AddCoinsPrefab = Resources.Load<AddCoinsUI>("Prefab/AddCoinsUI");
            CellPermitShowPrefab = Resources.Load<CellPermitShow>("Prefab/CellPermitShowPrefab");
        }

        public Character SpawnHeroAt(Transform socket)
        {
            var hero = LeanPool.Spawn(HeroPrefab, socket.position, socket.rotation);
            Pawns.Add(hero);
            return hero;
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < Pawns.Count; i++)
            {
                Pawns[i].Tick(deltaTime);
            }
        }

        public void FixedTick(float deltaTime)
        {
            for (int i = 0; i < Pawns.Count; i++)
            {
                Pawns[i].FixedTick(deltaTime);
            }
        }

        public void SetGameGrid(HexGrid hexGrid)
        {
            Width = hexGrid.Width;
            Height = hexGrid.Height;
            Cells = hexGrid.Cells.ToList();
            GameGrid = hexGrid;
            BuildingDataManager.Init();
            InitHexMapSuccess = true;
        }

        public Placeable SpawnWork(Placeable placeableGo)
        {
            var work = LeanPool.Spawn(placeableGo, WorldSocket);
            return work;
        }

        public void GetRandomBuilding()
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

        public void GetRandomCrop()
        {
            var r = Random.value;
            foreach (var itemId in ItemDataManager.CropIDs)
            {
                if (r < ItemDataManager.ResWeights[itemId])
                {
                    Debug.Log($"GetRandomItem: {itemId}");
                    AddItem(itemId, 1);
                    return;
                }
            }

            Debug.Log($"GetRandomItem: {ItemDataManager.CropIDs[-1]}");
            AddItem(ItemDataManager.CropIDs[-1], 1);
        }

        public void GetRandomLand()
        {
            var r = Random.value;
            foreach (var itemId in ItemDataManager.LandIDs)
            {
                if (r < ItemDataManager.LandWeights[itemId])
                {
                    Debug.Log($"GetRandomItem: {itemId}");
                    AddItem(itemId, 1);
                    return;
                }
            }

            Debug.Log($"GetRandomItem: {ItemDataManager.LandIDs[-1]}");
            AddItem(ItemDataManager.LandIDs[-1], 1);
        }

        public ItemIcon SpawnItemIcon(ItemType itemType)
        {
            switch (itemType)
            {
                case ItemType.Land:
                    return LeanPool.Spawn(LandIconPrefab);
                case ItemType.Crop:
                    return LeanPool.Spawn(CropIconPrefab);
                case ItemType.Building:
                    return LeanPool.Spawn(BuildingIconPrefab);
                case ItemType.Food:
                    break;
            }

            return null;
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
            AddCoins(sellNum * price);
        }

        public void AddCoins(int num)
        {
            Coins += num;
            Coins = Mathf.Max(Coins, 0);
        }

        public void AddExp(int num)
        {
            Exp += num;
            Exp = Mathf.Max(Exp, 0);
        }

        public HexCell GetCell(HexCoordinates coordinates)
        {
            var index = GetCellIndex(coordinates);
            if (index >= 0 && index < Cells.Count)
            {
                return Cells[index];
            }

            return null;
        }

        public HexCell GetCell(Vector3Int vector3Int)
        {
            var coord = new HexCoordinates(vector3Int.x, vector3Int.y);
            int index = GetCellIndex(coord);
            return index < Cells.Count ? Cells[index] : null;
        }

        public Placeable SpawnBuilding(GameObject prefab)
        {
            var pawn = LeanPool.Spawn(prefab).GetComponent<Placeable>();
            Pawns.Add(pawn);
            return pawn;
        }

        public Placeable SpawnCrop()
        {
            var pawn = LeanPool.Spawn(CropPrefab).GetComponent<Placeable>();
            Pawns.Add(pawn);
            return pawn;
        }

        public bool TryCostCoins(int cost)
        {
            if (cost > Coins) return false;
            AddCoins(-cost);
            return true;
        }

        public bool TryCostExp(int cost)
        {
            if (cost > Exp) return false;
            AddExp(-cost);
            return true;
        }

        public int GetCellIndex(HexCoordinates coordinates)
        {
            return Width + coordinates.X + 2 * (coordinates.Y + Height) * Width + coordinates.Y / 2;
        }

        public bool CheckCoinCost(int cost)
        {
            return cost <= Coins;
        }

        public void RegisterCamera(CameraController cameraController)
        {
            CameraController = cameraController;
        }

        public void SetCurrentWork(ItemType itemType)
        {
            CurrentPlace = itemType;
        }

        public void ClosePlaceable()
        {
            GameUI.ClosePlaceable();
        }

        public void RegisterGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void RegisterInput(PlayerInput playerInput)
        {
            GamePlayerInput = playerInput;
        }

        public BuildingShow SpawnBuildingShow(int buildingID)
        {
            return LeanPool.Spawn(ItemDataManager.GetBuildingShow(buildingID)).GetComponent<BuildingShow>();
        }

        public CellPermitShow SpawnCellPermitShow()
        {
            return LeanPool.Spawn(CellPermitShowPrefab);
        }

        public CardUI SpawnCard(int cardID, Transform parent, bool hasCost = false)
        {
            var card = LeanPool.Spawn(CardUIPrefab, parent, false);
            card.SetItem(cardID);
            card.SetCostEnable(hasCost);
            return card;
        }

        public CardUI SpawnCardPack(int cardID, Transform parent, bool hasCost = false)
        {
            var card = LeanPool.Spawn(CardPackPrefab, parent, false);
            card.SetItem(cardID);
            card.SetCostEnable(hasCost);
            return card;
        }

        public void RegisterShop(Shop shop)
        {
            GameShop = shop;
        }

        public void RegisterTaskManager(TaskManager task)
        {
            TaskManager = task;
        }
    }
}