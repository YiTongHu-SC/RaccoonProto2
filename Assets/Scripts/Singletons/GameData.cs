using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Matrix;
using UI;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        public Hero Hero;
        public Item ItemPawn;
        public ItemIcon ItemIconGo;
        public ItemSlotUI ItemSlotGo;
        public ShowItemInfoUI ShowItemInfoGo;
        public Dictionary<int, ItemData> ItemDataDict => _itemDataDict;
        private Dictionary<int, ItemData> _itemDataDict;
        private Dictionary<int, Sprite> _itemSpriteDict;
        private List<float> _cumulativeProbability;
        private List<ItemDropRate> _dropRates;
        private Hero _hero;
        private Loot[] _lootObjects;
        public List<ItemSlot> PackData;
        public HealthBarComponent HealthBar;
        public RectTransform HealthBarSocket { get; set; }
        public int CurrentTimeTick { get; set; }
        public int Coins { get; private set; }

        public float TimeProgress => (float)CurrentTimeTick / GameConfig.Instance.TotalTimeLen;

        public InputManager InputManager { get; set; }

        public Vector2 MousePosition => Input.mousePosition;
        public ItemData CurrentPointerItem { get; set; }

        public override void Init()
        {
            Coins = 0;
            _itemDataDict = new Dictionary<int, ItemData>();
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _cumulativeProbability = new List<float>();
            PackData = new List<ItemSlot>();
            for (int i = 0; i < GameConfig.Instance.MaxSlots; i++)
            {
                PackData.Add(new ItemSlot(slotId: i));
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
            HealthBar = Resources.Load<HealthBarComponent>("Prefabs/HealthBar");
            ItemPawn = Resources.Load<Item>("Prefabs/ItemPawn");
            ItemIconGo = Resources.Load<ItemIcon>("Prefabs/ItemIcon");
            ItemSlotGo = Resources.Load<ItemSlotUI>("Prefabs/ItemSlot");
            ShowItemInfoGo = Resources.Load<ShowItemInfoUI>("Prefabs/ShowItemInfo");
            _lootObjects = Resources.LoadAll<Loot>("Prefabs/LootObjects");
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

        public int TryAddHeroItem(ItemData itemData)
        {
            if (itemData.StackAble)
            {
                // 可叠加物品
                // 检查是否在背包中
                foreach (var itemSlot in PackData.Where(itemSlot =>
                             itemSlot.HasItem && itemSlot.HoldItem.ItemID == itemData.ItemID))
                {
                    itemSlot.Num += 1;
                    return itemSlot.SlotId;
                }
            }

            // 如果不在背包中，尝试添加进背包
            foreach (var itemSlot in PackData.Where(itemSlot => !itemSlot.HasItem))
            {
                itemSlot.SetItem(itemData);
                return itemSlot.SlotId;
            }

            // 背包满了，返回false
            return -1;
        }

        public void AddItem(int slotId, ItemData itemData, int num)
        {
            if (itemData.StackAble)
            {
                // 可叠加物品
                if (PackData[slotId].HasItem)
                {
                    PackData[slotId].Num += num;
                }
                else
                {
                    PackData[slotId].SetItem(itemData, num);
                }
            }
            else
            {
                PackData[slotId].SetItem(itemData);
            }
        }

        public void RemoveItem(int slotId)
        {
            PackData[slotId].ResetSlot();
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

        public ItemData GetItemData(int itemID)
        {
            return _itemDataDict[itemID];
        }

        private void RegisterHero(Hero hero)
        {
            _hero = hero;
            _hero.Health.RegisterDamageEvent(UpdateHealth);
            _hero.Health.RegisterDeathEvent(DeregisterHero);
            _hero.Hunger.RegisterEvent(UpdateHunger);
        }

        private void DeregisterHero()
        {
            _hero.Health.DeregisterDamageEvent(UpdateHealth);
            _hero.Health.DeregisterDeathEvent(DeregisterHero);
            _hero.Hunger.DeregisterEvent(UpdateHunger);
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
            var hero = LeanPool.Spawn(Hero, t.position, t.rotation);
            hero.Initialize();
            RegisterHero(hero);
        }

        public void SpawnLootObject(Transform t)
        {
            var n = _lootObjects.Length;
            LeanPool.Spawn(_lootObjects[Random.Range(0, n)], t.position, t.rotation);
        }

        public ItemSlot GetSlotData(int i)
        {
            return PackData[i];
        }
    }
}