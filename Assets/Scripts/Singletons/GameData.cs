using System.Collections.Generic;
using Core.Input;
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
        private Food FoodPrefab { get; set; }
        public Placeable PlaceablePrefab { get; private set; }
        public HexCellArea HexCellAreaPrefab { get; private set; }
        public ItemIcon ItemIconPrefab { get; private set; }
        public HexCell CellPrefab { get; set; }
        public DetailUI CropDetailPrefab { get; set; }
        public DetailUI BuildingDetailPrefab { get; set; }
        public DetailUI UIDetailPrefab { get; set; }
        public HexGrid GameGrid { get; private set; }
        public GameManager GameManager { get; set; }
        public InputManager InputManager { get; set; }
        public BuildingDataManager BuildingDataManager { get; private set; }
        public ItemDataManager ItemDataManager { get; private set; }
        public Dictionary<int, int> AllItemNum { get; private set; }
        public List<Pawn> Pawns { get; private set; }
        public long Coins { get; private set; }
        public bool InitHexMapSuccess { get; set; }
        public List<HexCell> Cells { get; private set; }
        private int Height { get; set; }
        private int Width { get; set; }
        public AnimalBark AnimalBarkPrefab { get; private set; }
        public CardUI CardUIPrefab { get; private set; }
        public CardUI CardPackPrefab { get; private set; }
        public List<Vector2Int> NeighbourVec { get; private set; }
        public CameraController CameraController { get; private set; }
        public TipUI TipUIPrefab { get; private set; }
        public AddPropsUI AddCoinsPrefab { get; private set; }
        public AddPropsUI AddCropsPrefab { get; private set; }
        public ItemType CurrentPlace { get; private set; }
        public GameUI GameUI { get; private set; }
        public PlayerInput GamePlayerInput { get; private set; }
        public Shop GameShop { get; private set; }
        public TaskManager TaskManager { get; private set; }
        public GameProcessManager GameProcessManager { get; private set; }
        public RandomCardPool RandomCardPoolCommon { get; private set; }
        public GameCardRecord GameCardRecord { get; private set; }
        public PlaceVFX FogVfxPrefab { get; private set; }
        public PlaceVFX CelebrateFireworkVfxPrefab { get; private set; }
        public PlaceVFX LightingVfxPrefab { get; private set; }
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
        public Dictionary<int, int> ItemCount { get; private set; }
        public List<Cloud> CloudPrefabs { get; private set; }
        public PlaceVFX RainVFXPrefab { get; private set; }
        public WorldPropManager WorldPropManager { get; set; }
        public SaveManager SaveManager { get; private set; }
        public LoadGameSocketUI LoadGameSocketUIPrefab { get; private set; }
        public Character EnemyPrefab { get; private set; }
        public bool IsActiveRainBuffCropGrowAbility { get; set; }
        public bool IsOnRain { get; set; }
        public bool IsActiveBirdClickBuff { get; set; }
        public bool IsGridInitComplete { get; set; }
        public int TotalItems => GameProcessManager.TotalItemNum;
        public PlantCropTool PlantCropToolPrefab { get; private set; }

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
            CloudPrefabs = new List<Cloud>();
            LoadData();
            PreloadSpawnCells();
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
            InitItemNums();
            Coins = GameConfig.Instance.InitCoins;
            RealStamina = GameConfig.Instance.InitStamina * RaccoonMath.IntRate;
            RealMaxStamina = GameConfig.Instance.MaxStamina * RaccoonMath.IntRate;
            CurrentPlace = ItemType.None;
            GameCardRecord = new GameCardRecord(GameConfig.Instance.CardPriceData);
            GameCardRecord.Init();
            TaskDataManager = new TaskDataManager();
            TaskDataManager.Init();
            ItemCount = new Dictionary<int, int>();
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
        }

        public void LoadDataMain()
        {
            LoadGameSocketUIPrefab = Resources.Load<LoadGameSocketUI>("Prefab/LoadGameSocketUIPrefab");
        }

        private void LoadData()
        {
            FoodPrefab = Resources.Load<Food>("Prefab/Food");
            CropPrefab = Resources.Load<Crop>("Prefab/Crop");
            PlaceablePrefab = Resources.Load<Placeable>("Prefab/Work");
            ItemIconPrefab = Resources.Load<ItemIcon>("Prefab/ItemIcon");
            HexCellAreaPrefab = Resources.Load<HexCellArea>("Prefab/HexCellArea");
            CellPrefab = Resources.Load<HexCell>("Prefab/HexCell");
            CardUIPrefab = Resources.Load<CardUI>("Prefab/CardUIPrefab");
            CardPackPrefab = Resources.Load<CardUI>("Prefab/CardPackPrefab");
            TipUIPrefab = Resources.Load<TipUI>("Prefab/TipUI");
            AddCoinsPrefab = Resources.Load<AddPropsUI>("Prefab/AddCoinsTip");
            AddCropsPrefab = Resources.Load<AddPropsUI>("Prefab/AddCropsTip");
            FogVfxPrefab = Resources.Load<PlaceVFX>("Prefab/FogEffectPrefab");
            LightingVfxPrefab = Resources.Load<PlaceVFX>("Prefab/LightingVfx");
            CelebrateFireworkVfxPrefab = Resources.Load<PlaceVFX>("Prefab/CelebrateFireworkVfxPrefab");
            CropDetailPrefab = Resources.Load<DetailUI>("Prefab/CropDetailPrefab");
            BuildingDetailPrefab = Resources.Load<DetailUI>("Prefab/BuildingDetailPrefab");
            UIDetailPrefab = Resources.Load<DetailUI>("Prefab/UIDetailPrefab");
            CloudPrefabs.Add(Resources.Load<Cloud>("Prefab/Cloud_0"));
            CloudPrefabs.Add(Resources.Load<Cloud>("Prefab/Cloud_1"));
            CloudPrefabs.Add(Resources.Load<Cloud>("Prefab/Cloud_2"));
            CloudPrefabs.Add(Resources.Load<Cloud>("Prefab/Cloud_3"));
            CloudPrefabs.Add(Resources.Load<Cloud>("Prefab/Cloud_4"));
            RainVFXPrefab = Resources.Load<PlaceVFX>("Prefab/RainVfxPrefab");
            EnemyPrefab = Resources.Load<Character>("Prefab/Characters/EnemyBird");
            AnimalBarkPrefab = Resources.Load<AnimalBark>("Prefab/AnimalBark");
            PlantCropToolPrefab = Resources.Load<PlantCropTool>("Prefab/PlantCropToolPrefab");
        }

        public void InitPlay()
        {
            IsGridInitComplete = false;
            IsOnRain = false;
            IsActiveBirdClickBuff = false;
            IsActiveCropGrowAbility = false;
            IsActiveRainBuffCropGrowAbility = false;
        }

        public Placeable SpawnPlantCropTool(HexCell cell)
        {
            var plantCropTool = LeanPool.Spawn(PlantCropToolPrefab);
            plantCropTool.SetItemData(0);
            cell.CellHold.SetPlantTool(plantCropTool);
            return plantCropTool;
        }

        public Character SpawnCharacter(Character character, Transform socket)
        {
            var hero = LeanPool.Spawn(character, socket.position, socket.rotation);
            TryAddPawn(hero);
            return hero;
        }

        public Character SpawnEnemy(Transform posAt)
        {
            var character = LeanPool.Spawn(EnemyPrefab, posAt.position, posAt.rotation);
            TryAddPawn(character);
            return character;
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
            WorldPropManager.Tick(deltaTime);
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

        public void RegisterGameGrid(HexGrid hexGrid)
        {
            GameGrid = hexGrid;
        }

        public void InitGameGrid()
        {
            Width = GameGrid.Width;
            Height = GameGrid.Height;
            Cells = GameGrid.Cells;
            InitHexMapSuccess = true;
            BuildingDataManager.RefreshInitCell();
        }

        public ItemIcon SpawnItemIcon()
        {
            return LeanPool.Spawn(ItemIconPrefab);
        }

        public void AddCoins(long num)
        {
            Coins += num;
            GameEvent.Instance.UpdateCoinsEvent.RaiseEvent(Coins);
            GameEvent.Instance.UpdateProduceCoinsEvent.RaiseEvent(num);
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
            return GetCell(coord);
        }

        public HexCell GetCell(HexCoordinates coordinates)
        {
            foreach (var cell in Cells)
            {
                if (cell.Coord.Equals(coordinates))
                {
                    return cell;
                }
            }

            return null;
        }

        public Placeable SpawnBuilding(GameObject prefab, int itemID)
        {
            var pawn = LeanPool.Spawn(prefab).GetComponent<Placeable>();
            pawn.SetItemData(itemID);
            TryAddPawn(pawn);
            return pawn;
        }

        public Placeable SpawnCrop(int itemID)
        {
            var pawn = LeanPool.Spawn(CropPrefab).GetComponent<Placeable>();
            pawn.SetItemData(itemID);
            TryAddPawn(pawn);
            return pawn;
        }

        public bool TryCostCoins(long cost)
        {
            if (cost > Coins) return false;
            Coins -= cost;
            return true;
        }

        public bool TryCostStamina(int cost)
        {
            if (cost > RealStamina) return false;
            AddStamina(-cost);
            return true;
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

        public void RegisterSaveManager(SaveManager saveManager)
        {
            SaveManager = saveManager;
        }

        public void RegisterInput(PlayerInput playerInput)
        {
            GamePlayerInput = playerInput;
        }

        public BuildingShow SpawnBuildingShow(int buildingID)
        {
            return LeanPool.Spawn(ItemDataManager.GetBuildingShow(buildingID)).GetComponent<BuildingShow>();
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

        public PlaceVFX SpawnFogVfx(Vector2 pos)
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

        public DetailUI SpawnShowDetail()
        {
            return LeanPool.Spawn(UIDetailPrefab, GameUI.DetailSocket, false);
        }

        private bool TryAddPawn(Pawn pawn)
        {
            if (Pawns.Contains(pawn)) return false;
            Pawns.Add(pawn);
            if (pawn is Placeable placeable)
            {
                if (ItemCount.ContainsKey(placeable.ItemID))
                {
                    ItemCount[placeable.ItemID] += 1;
                }
                else
                {
                    ItemCount.Add(placeable.ItemID, 1);
                }
            }

            return true;
        }

        public bool TryRemovePawn(Pawn pawn)
        {
            if (!Pawns.Contains(pawn)) return false;
            Pawns.Remove(pawn);
            if (pawn is Placeable placeable)
            {
                if (ItemCount.ContainsKey(placeable.ItemID) && ItemCount[placeable.ItemID] > 0)
                {
                    ItemCount[placeable.ItemID] -= 1;
                }
            }

            return true;
        }

        private void PreloadSpawnCells()
        {
            int count = GameConfig.Instance.PreloadNum;
            HexCell[] buffer = new HexCell[count];
            for (int i = 0; i < count; i++)
            {
                buffer[i] = LeanPool.Spawn(CellPrefab);
            }

            for (int i = 0; i < count; i++)
            {
                LeanPool.Despawn(buffer[i]);
            }
        }

        public Food SpawnFood(int foodId, Transform socket)
        {
            var food = LeanPool.Spawn(FoodPrefab, socket);
            food.SetItemData(foodId);
            return food;
        }

        public void SetCoins(long coins)
        {
            Coins = coins;
        }

        public LoadGameSocketUI SpawnLoadGameSocketUI(SavingFileData savingFileData, Transform socket)
        {
            var loadGame = LeanPool.Spawn(LoadGameSocketUIPrefab, socket);
            loadGame.SetSavingData(savingFileData);
            return loadGame;
        }

        public void AddRainProbability(float totalAddProbability)
        {
            WorldPropManager.RainProps.AddRainProbability(totalAddProbability);
        }

        public void SpawnAnimalBark(Vector2 position)
        {
            LeanPool.Spawn(AnimalBarkPrefab, position, Quaternion.identity);
        }
    }
}