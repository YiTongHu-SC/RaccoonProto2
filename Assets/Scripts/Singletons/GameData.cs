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
        public ItemIcon ItemIcon;
        public ItemSlot ItemSlot;
        public List<ItemData> HeroItemData;
        private Dictionary<int, ItemData> _itemDataDict;
        private Dictionary<int, Sprite> _itemSpriteDict;
        private List<float> _cumulativeProbability;
        private List<ItemDropRate> _dropRates;
        public int MaxSlots = 12;
        private Hero _hero;
        private Loot[] _lootObjects;
        public HealthBarComponent HealthBar;
        public RectTransform HealthBarSocket { get; set; }
        public int CurrentTimeTick { get; set; }
        public int Coins { get; private set; }

        public float TimeProgress => (float)CurrentTimeTick / GameConfig.Instance.TotalTimeLen;

        public InputManager InputManager { get; set; }

        public override void Init()
        {
            Coins = 0;
            HeroItemData = new List<ItemData>();
            _itemDataDict = new Dictionary<int, ItemData>();
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _cumulativeProbability = new List<float>();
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
            ItemIcon = Resources.Load<ItemIcon>("Prefabs/ItemIcon");
            ItemSlot = Resources.Load<ItemSlot>("Prefabs/ItemSlot");
            Debug.Log("read data complete");
            _lootObjects = Resources.LoadAll<Loot>("Prefabs/LootObjects");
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

        public bool TryAddHeroItem(ItemData data)
        {
            bool addRes = false;
            if (HeroItemData.Count < MaxSlots)
            {
                HeroItemData.Add(data);
                addRes = true;
            }

            return addRes;
        }

        public void RemoveItem(ItemData data)
        {
            HeroItemData.Remove(data);
        }

        public ItemData GetRandomItem()
        {
            // 依据掉落概率表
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
    }
}