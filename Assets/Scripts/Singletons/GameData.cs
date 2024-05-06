using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Data;
using Lean.Pool;
using Matrix;
using UI;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Singletons
{
    [Serializable]
    public struct ItemBuff
    {
        public int ItemID;
        public List<BuffData> BuffData;
    }

    [Serializable]
    public class BlockUnit
    {
        public bool IsHighLight { get; private set; }
        private BlockShow _blockSocket;
        private BlockShow _blockShow;
        private Vector2 Position { get; set; }
        private List<BlockShow> _blockShows;

        public BlockUnit(Vector2Int pos)
        {
            Position = pos;
            _blockShows = new List<BlockShow>();
        }

        public void Init()
        {
            _blockSocket = LeanPool.Spawn(GameData.Instance.BlockShowSocketGo);
            _blockSocket.SetOwner(this);
            _blockSocket.SetPos(Position);
        }

        public void Reset()
        {
        }

        public void SetHighLight(bool highlight)
        {
            IsHighLight = highlight;
            if (IsHighLight)
            {
                if (!_blockShow || !_blockShow.IsActive)
                {
                    _blockShow = LeanPool.Spawn(GameData.Instance.BlockShowGo, _blockSocket.transform);
                    _blockShow.SetOwner(this);
                    _blockShow.SetPos(Position);
                }
            }
            else
            {
                if (_blockShow && _blockShow.IsActive)
                {
                    _blockShow.DespawnSelf();
                }
            }
        }

        public void SetBlock(BlockType blockType)
        {
            switch (blockType)
            {
                case BlockType.None:
                    foreach (var block in _blockShows)
                    {
                        block.DespawnSelf();
                    }

                    _blockShows.Clear();
                    break;
                case BlockType.FarmLand:
                    if (!CheckHas(BlockType.FarmLand))
                    {
                        var farmLand = LeanPool.Spawn(GameData.Instance.FarmLandGo, _blockSocket.transform);
                        farmLand.SetOwner(this);
                        farmLand.SetPos(Position);
                        _blockShows.Add(farmLand);
                    }

                    break;
                case BlockType.Seed:
                    if (!CheckHas(BlockType.Seed) && CheckHas(BlockType.FarmLand))
                    {
                        var seed = LeanPool.Spawn(GameData.Instance.SeedGo, _blockSocket.transform);
                        seed.SetOwner(this);
                        seed.SetPos(Position);
                        _blockShows.Add(seed);
                    }

                    break;
            }
        }

        public bool CheckHas(BlockType blockType)
        {
            foreach (var block in _blockShows)
            {
                if (block.IsActive && block.BlockType == blockType)
                {
                    return true;
                }
            }

            return false;
        }

        public void RemoveBlock(BlockShow blockShow)
        {
            _blockShows.Remove(blockShow);
        }
    }

    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        [SerializeField] private string HeroPrefabName;
        [SerializeField] private List<ItemBuff> _itemBuffs;
        private Pawn EnemyGo;
        private Character _heroGo;
        private Dictionary<int, ItemData> _itemDataDict;
        private Dictionary<int, Sprite> _itemSpriteDict;
        private List<float> _cumulativeProbability;
        private List<ItemDropRate> _dropRates;
        public BlockShow BlockShowSocketGo;
        public BlockShow BlockShowGo { get; set; }
        public BlockShow FarmLandGo { get; set; }
        public BlockShow SeedGo { get; set; }
        public GameManager GameManager { get; set; }
        public Dictionary<int, List<BuffData>> BuffDict { get; set; }
        public Item ItemPawn { get; private set; }
        public ItemIcon ItemIconGo { get; private set; }
        public SlotUI SlotUIGo { get; private set; }
        public ShowItemInfoUI ShowItemInfoGo { get; private set; }
        public WorkAbleObject WorkAbleObjectGo { get; private set; }
        public Dictionary<int, ItemData> ItemDataDict => _itemDataDict;
        public Character Hero { get; private set; }
        private Pawn[] _lootObjects;
        public PackData Pack { get; private set; }
        public HealthBarComponent HealthBar { get; private set; }
        public RectTransform HealthBarSocket { get; set; }
        public int CurrentTimeTick { get; set; }
        public int Coins { get; private set; }
        public RectTransform ItemSocket { get; set; }
        private List<Pawn> Enemies { get; set; }
        public float TimeProgress => Mathf.Clamp01((float)CurrentTimeTick / GameConfig.Instance.TotalTimeLen);
        public Dictionary<Vector2Int, BlockUnit> BlockUnits { get; set; }
        public InputManager InputManager { get; set; }

        public Vector2 MousePosition => Input.mousePosition;
        public ItemData CurrentPointerItem { get; set; }
        public Camera Camera { get; set; }
        public BlockType CurrentBrush { get; set; }
        public List<WorkAbleObject> WorkAbleObjects { get; set; }
        public WorkAbleObject CurrentWorkable { get; set; }
        public RefuelEnergyWork RefuelEnergyWork { get; set; }

        public override void Init()
        {
            Coins = 0;
            CurrentBrush = BlockType.None;
            _itemDataDict = new Dictionary<int, ItemData>();
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _cumulativeProbability = new List<float>();
            Pack = new PackData(GameConfig.Instance.MaxSlots);
            Enemies = new List<Pawn>();
            WorkAbleObjects = new List<WorkAbleObject>();

            // 初始化Buff
            BuffDict = new Dictionary<int, List<BuffData>>();
            foreach (var itemBuff in _itemBuffs)
            {
                BuffDict.Add(itemBuff.ItemID, itemBuff.BuffData);
            }

            LoadData();
            // 初始化地块
            BlockUnits = new Dictionary<Vector2Int, BlockUnit>();
            for (int i = -GameConfig.Instance.PlanetSize[0]; i < GameConfig.Instance.PlanetSize[0]; i++)
            {
                for (int j = -GameConfig.Instance.PlanetSize[1]; j < GameConfig.Instance.PlanetSize[1]; j++)
                {
                    var pos = new Vector2Int(i, j);
                    BlockUnits.Add(pos, new BlockUnit(pos));
                }
            }

            foreach (var blockUnit in BlockUnits.Values)
            {
                blockUnit.Init();
            }
        }

        private void LoadData()
        {
            // 加载道具表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/道具表");
            var itemDataList = CSVSerializer.Deserialize<ItemData>(itemTableData.text);
            foreach (var itemData in itemDataList)
            {
                _itemDataDict.Add(itemData.ItemID, itemData);
                var texture = Resources.Load<Texture2D>(itemData.FigurePath.Replace(".png", ""));
                var sp = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 32);
                _itemSpriteDict.Add(itemData.ItemID, sp);
            }

            // 加载掉落概率
            var itemDropData = Resources.Load<TextAsset>("Data/掉落表");
            _dropRates = CSVSerializer.Deserialize<ItemDropRate>(itemDropData.text).ToList();
            CalculateProbability();
            // 加载Prefabs
            _heroGo = Resources.Load<Character>("Prefabs/" + HeroPrefabName);
            HealthBar = Resources.Load<HealthBarComponent>("Prefabs/HealthBar");
            ItemPawn = Resources.Load<Item>("Prefabs/ItemPawn");
            ItemIconGo = Resources.Load<ItemIcon>("Prefabs/ItemIcon");
            SlotUIGo = Resources.Load<SlotUI>("Prefabs/ItemSlotUI");
            ShowItemInfoGo = Resources.Load<ShowItemInfoUI>("Prefabs/ShowItemInfo");
            WorkAbleObjectGo = Resources.Load<WorkAbleObject>("Prefabs/WorkObj");
            _lootObjects = Resources.LoadAll<Pawn>("Prefabs/LootObjects");
            EnemyGo = Resources.Load<Pawn>("Prefabs/Enemy");
            BlockShowGo = Resources.Load<BlockShow>("Prefabs/BlockShow");
            FarmLandGo = Resources.Load<BlockShow>("Prefabs/FarmLand");
            SeedGo = Resources.Load<BlockShow>("Prefabs/Seed");
            BlockShowSocketGo = Resources.Load<BlockShow>("Prefabs/BlockSocket");
            Debug.Log("read data complete");
        }

        private void CalculateProbability()
        {
            float current = 0;
            foreach (var itemWeight in _dropRates)
            {
                current += itemWeight.DropRate;
                _cumulativeProbability.Add(current);
            }

            for (int i = 0; i < _cumulativeProbability.Count; i++)
            {
                _cumulativeProbability[i] /= current;
            }
        }

        public void RegisterInputManager(InputManager inputManager)
        {
            InputManager = inputManager;
        }

        public void AddCoins(int num)
        {
            Coins += num;
        }

        public ItemData GetRandomItem()
        {
            // 依据掉落概率表
            // todo: 掉落有概率出bug，超出数组范围
            float val = Random.value;
            var index = 0;
            for (var i = 0; i < _cumulativeProbability.Count; i++)
            {
                if (!(val < _cumulativeProbability[i])) continue;
                index = i;
                break;
            }

            var itemDataSelect = (from itemDataPair in _itemDataDict
                where itemDataPair.Value.ItemType == _dropRates[index].ItemType &
                      itemDataPair.Value.ItemRarity == _dropRates[index].ItemRarity
                select itemDataPair.Key).ToList();
            var selectItemIndex = Random.Range(0, itemDataSelect.Count);
            return _itemDataDict[itemDataSelect[selectItemIndex]];
        }

        public Sprite GetItemSprite(int itemId)
        {
            return _itemSpriteDict[itemId];
        }

        private void RegisterHero(Character hero)
        {
            Hero = hero;
            Hero.Health.RegisterDamageEvent(UpdateHealth);
            Hero.Health.RegisterDeathEvent(DeregisterHero);
            Hero.Hunger.RegisterEvent(UpdateHunger);
        }

        private void DeregisterHero()
        {
            Hero.Health.DeregisterDamageEvent(UpdateHealth);
            Hero.Health.DeregisterDeathEvent(DeregisterHero);
            Hero.Hunger.DeregisterEvent(UpdateHunger);
        }

        private void UpdateHunger(float val)
        {
            GameEvent.Instance.UpdateHungerEvent.RaiseEvent(val);
        }

        private void UpdateHealth(float val)
        {
            GameEvent.Instance.UpdateHealthEvent.RaiseEvent(val);
        }

        public void SpawnHero(Transform t)
        {
            var hero = LeanPool.Spawn(_heroGo, t.position, t.rotation);
            // hero.Init();
            RegisterHero(hero);
        }

        public void SpawnLootObject(Transform t)
        {
            var n = _lootObjects.Length;
            var pawn = LeanPool.Spawn(_lootObjects[Random.Range(0, n)], t.position, t.rotation);
            // pawn.Init();
        }

        public ItemIcon SpawnItemIcon()
        {
            return LeanPool.Spawn(ItemIconGo, ItemSocket);
        }

        public Item SpawnItem(ItemData itemData)
        {
            var item = LeanPool.Spawn(ItemPawn);
            item.Init(itemData);
            return item;
        }

        public WorkAbleObject SpawnWorkAble(Transform socket)
        {
            return LeanPool.Spawn(WorkAbleObjectGo, socket.position, socket.rotation);
        }

        public Pawn SpawnEnemy(Transform socket)
        {
            Debug.Log("SpawnEnemy");
            var enemy = LeanPool.Spawn(EnemyGo, socket.position, socket.rotation);
            // enemy.Init();
            Enemies.Add(enemy);
            return enemy;
        }

        public void TryRemoveEnemy(Pawn enemy)
        {
            if (Enemies.Contains(enemy))
            {
                Enemies.Remove(enemy);
            }
        }

        public int GetEnemyNum()
        {
            return Enemies.Count;
        }

        public void AddWorkAble(WorkAbleObject workAbleObject)
        {
            WorkAbleObjects.Add(workAbleObject);
        }
    }
}