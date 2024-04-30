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
        public GameManager GameManager { get; set; }
        public Dictionary<int, List<BuffData>> BuffDict { get; set; }
        public Item ItemPawn { get; private set; }
        public ItemIcon ItemIconGo { get; private set; }
        public SlotUI SlotUIGo { get; private set; }
        public ShowItemInfoUI ShowItemInfoGo { get; private set; }
        public WorkObj WorkObjGo { get; private set; }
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

        public InputManager InputManager { get; set; }

        public Vector2 MousePosition => Input.mousePosition;
        public ItemData CurrentPointerItem { get; set; }
        public Camera Camera { get; set; }

        public override void Init()
        {
            Coins = 0;
            _itemDataDict = new Dictionary<int, ItemData>();
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _cumulativeProbability = new List<float>();
            BuffDict = new Dictionary<int, List<BuffData>>();
            Pack = new PackData(GameConfig.Instance.MaxSlots);
            Enemies = new List<Pawn>();
            foreach (var itemBuff in _itemBuffs)
            {
                BuffDict.Add(itemBuff.ItemID, itemBuff.BuffData);
            }

            LoadData();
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
            WorkObjGo = Resources.Load<WorkObj>("Prefabs/WorkObj");
            _lootObjects = Resources.LoadAll<Pawn>("Prefabs/LootObjects");
            EnemyGo = Resources.Load<Pawn>("Prefabs/Enemy");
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

        public WorkObj SpawnWorkAble(Transform socket)
        {
            return LeanPool.Spawn(WorkObjGo, socket.position, socket.rotation);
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
    }
}