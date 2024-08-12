using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Matrix.Tools;
using Raccoon.Core;
using Raccoon.Grid;
using UnityEngine;
using UI;
using Unity.Mathematics;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        private Crop CropPrefab { get; set; }
        public Placeable PlaceablePrefab { get; private set; }
        public HexCellArea HexCellAreaPrefab { get; private set; }
        public ItemIcon ItemIconPrefab { get; private set; }
        public HexCell CellPrefab { get; set; }
        public DetailUI CropDetailPrefab { get; set; }
        public DetailUI BuildingDetailPrefab { get; set; }
        public HexGrid GameGrid { get; private set; }
        public GameManager GameManager { get; set; }
        public InputManager InputManager { get; set; }
        public BuildingDataManager BuildingDataManager { get; private set; }
        public ItemDataManager ItemDataManager { get; private set; }
        public Dictionary<int, int> AllItemNum { get; private set; }
        public List<Pawn> Pawns { get; private set; }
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

        public RandomCardPool RandomCardPoolCommon { get; private set; }

        // public RandomCardPool RandomCardPoolRare { get; private set; }
        public GameCardRecord GameCardRecord { get; private set; }
        public PlaceVFX FogVfxPrefab { get; private set; }
        public PlaceVFX CelebrateFireworkVfxPrefab { get; private set; }
        public Camera UICamera => CameraController.UICamera;
        public Camera MainCamera => CameraController.MainCamera;
        public CoinsTask CoinsTask { get; private set; }
        public Camera OverlayCamera { get; set; }
        public int RealStamina { get; private set; }
        public int RealMaxStamina { get; private set; }
        public int CurrentStaminaCount => RealStamina / (GameConfig.Instance.ClickStamina * RaccoonMath.IntRate);
        public SoundManager SoundManager { get; set; }
        public TaskDataManager TaskDataManager { get; set; }
        public Shop Shop { get; set; }
        public bool IsOnDetail { get; set; }
        public bool IsStaminaFull => RealStamina == RealMaxStamina;
        public LevelDirector LevelDirector { get; set; }
        public bool IsActiveCropGrowAbility { get; set; }

        public GameData(int width)
        {
            Width = width;
        }

        public override void Init()
        {
            NeighbourVec = new List<Vector2Int>
            {
                new(0, 1),
                new(-1, 1),
                new(-1, 0),
                new(0, -1),
                new(1, -1),
                new(1, 0)
            };
            LoadData();
            InitHexMapSuccess = false;
            Cells = new List<HexCell>();
            Pawns = new List<Pawn>();
            BuildingDataManager = new BuildingDataManager();
            ItemDataManager = new ItemDataManager();
            GameProcessManager = new GameProcessManager();
            RandomCardPoolCommon = new RandomCardPool(GameConfig.Instance.CardPoolDataCommon);
            // 初始化
            ItemDataManager.Init();
            GameProcessManager.Init();
            RandomCardPoolCommon.Init();
            GameProcessManager.UnlockInitItems();
            InitItemNums();
            Coins = GameConfig.Instance.InitCoins;
            RealStamina = GameConfig.Instance.InitStamina * RaccoonMath.IntRate;
            RealMaxStamina = GameConfig.Instance.MaxStamina * RaccoonMath.IntRate;
            CurrentPlace = ItemType.None;
            GameCardRecord = new GameCardRecord(GameConfig.Instance.CardPriceData);
            GameCardRecord.Init();
            TaskDataManager = new TaskDataManager();
            TaskDataManager.Init();
            IsActiveCropGrowAbility = false;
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
            CropPrefab = Resources.Load<Crop>("Prefab/Crop");
            PlaceablePrefab = Resources.Load<Placeable>("Prefab/Work");
            ItemIconPrefab = Resources.Load<ItemIcon>("Prefab/ItemIcon");
            HexCellAreaPrefab = Resources.Load<HexCellArea>("Prefab/HexCellArea");
            CellPrefab = Resources.Load<HexCell>("Prefab/HexCell");
            CardUIPrefab = Resources.Load<CardUI>("Prefab/CardUIPrefab");
            CardPackPrefab = Resources.Load<CardUI>("Prefab/CardPackPrefab");
            TipUIPrefab = Resources.Load<TipUI>("Prefab/TipUI");
            AddCoinsPrefab = Resources.Load<AddCoinsUI>("Prefab/AddCoinsUI");
            CellPermitShowPrefab = Resources.Load<CellPermitShow>("Prefab/CellPermitShowPrefab");
            FogVfxPrefab = Resources.Load<PlaceVFX>("Prefab/FogEffectPrefab");
            CelebrateFireworkVfxPrefab = Resources.Load<PlaceVFX>("Prefab/CelebrateFireworkVfxPrefab");
            CropDetailPrefab = Resources.Load<DetailUI>("Prefab/CropDetailPrefab");
            BuildingDetailPrefab = Resources.Load<DetailUI>("Prefab/BuildingDetailPrefab");
        }

        public Character SpawnCharacter(Character character, Transform socket)
        {
            var hero = LeanPool.Spawn(character, socket.position, socket.rotation);
            TryAddPawn(hero);
            return hero;
        }

        public void Tick(float deltaTime)
        {
            for (int i = 0; i < Pawns.Count; i++)
            {
                if (Pawns[i] && !Pawns[i].IsDead)
                {
                    Pawns[i].Tick(deltaTime);
                }
            }

            LevelDirector.Tick(deltaTime);
        }

        public void FixedTick(float deltaTime)
        {
            for (int i = 0; i < Pawns.Count; i++)
            {
                if (Pawns[i] && !Pawns[i].IsDead)
                {
                    Pawns[i].FixedTick(deltaTime);
                }
            }

            LevelDirector.FixedTick(deltaTime);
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

        public ItemIcon SpawnItemIcon()
        {
            return LeanPool.Spawn(ItemIconPrefab);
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="num"> real num </param>
        public void AddStamina(int num)
        {
            RealStamina += num;
            RealStamina = Mathf.Clamp(RealStamina, 0, RealMaxStamina);
            if (CurrentStaminaCount == 0)
            {
                GameEvent.Instance.OnStaminaRunOut.RaiseEvent();
            }
        }

        public void SetStaminaFull()
        {
            AddStamina(RealMaxStamina);
            GameEvent.Instance.OnStaminaFull.RaiseEvent();
        }

        public HexCell GetCell(Vector2 pos)
        {
            var coord = HexCoordinates.FromPosition(pos);
            var index = GetCellIndex(coord);
            if (index >= 0 && index < Cells.Count)
            {
                return Cells[index];
            }

            return null;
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
            TryAddPawn(pawn);
            return pawn;
        }

        public Placeable SpawnCrop()
        {
            var pawn = LeanPool.Spawn(CropPrefab).GetComponent<Placeable>();
            TryAddPawn(pawn);
            return pawn;
        }

        public bool TryCostCoins(int cost)
        {
            if (cost > Coins) return false;
            AddCoins(-cost);
            return true;
        }

        public bool TryCostStamina(int cost)
        {
            if (cost > RealStamina) return false;
            AddStamina(-cost);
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

        public CardUI SpawnCard(int cardID, Transform parent, bool hasCost = false, bool hasChoose = false)
        {
            var card = LeanPool.Spawn(CardUIPrefab, parent, false);
            // card.ResetAnchor();
            card.SetItem(cardID);
            card.SetCostEnable(hasCost);
            card.SetChooseEnable(hasChoose);
            return card;
        }

        public CardUI SpawnCardPack(int cardID, Transform parent, bool hasCost = true)
        {
            var card = LeanPool.Spawn(CardPackPrefab, parent, false);
            // card.ResetAnchor();
            card.SetItem(cardID);
            card.SetCostEnable(hasCost);
            card.SetChooseEnable(true);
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

        public void RegisterTaskCoins(CoinsTask coinsTask)
        {
            CoinsTask = coinsTask;
        }

        public PlaceVFX SpawnVfx(Vector2 pos)
        {
            return LeanPool.Spawn(FogVfxPrefab, pos, Quaternion.identity);
        }

        public PlaceVFX SpawnVfxCelebrate(Vector2 pos)
        {
            var vfx = LeanPool.Spawn(CelebrateFireworkVfxPrefab, OverlayCamera.transform);
            vfx.transform.localPosition = pos;
            return vfx;
        }

        public DetailUI SpawnCropDetail()
        {
            return LeanPool.Spawn(CropDetailPrefab, GameUI.DetailSocket, false);
        }

        public DetailUI SpawnBuildingDetail()
        {
            return LeanPool.Spawn(BuildingDetailPrefab, GameUI.DetailSocket, false);
        }

        public bool TryAddPawn(Pawn pawn)
        {
            if (Pawns.Contains(pawn)) return false;
            Pawns.Add(pawn);
            return true;
        }
    }
}