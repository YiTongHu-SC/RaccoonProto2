using System;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public enum ItemType
    {
        Junk,
        Equip,
        Relic
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare
    }

    [Serializable]
    public struct ItemData
    {
        public int ItemID;
        public string Name;
        public string FigurePath;
        public string Description;
        public ItemType ItemType;
        public ItemRarity ItemRarity;
        public int CoinsValue;
        public bool StackAble;
    }

    [Serializable]
    public struct ItemDropRate
    {
        public ItemType ItemType;
        public ItemRarity ItemRarity;
        public float DropRate;
    }

    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public class Item : MonoBehaviour, IPoolable
    {
        private ItemData _itemData;
        [SerializeField] private bool AutoDespawn = false;
        [SerializeField] private float LifeTime = 3;
        [SerializeField] private SpriteRenderer SpriteRenderer;
        private ItemComponent[] _components;
        public PawnController Controller { get; private set; }
        private bool _isActive;
        private float _timer;

        private void Awake()
        {
            Controller = GetComponent<PawnController>();
            _components = GetComponents<ItemComponent>();
        }

        private void Start()
        {
            _timer = 0;
            _isActive = true;
        }

        public void OnSpawn()
        {
            _timer = 0;
            _isActive = true;
            Controller.SetRotation(0);
        }

        public void OnDespawn()
        {
            foreach (var itemComponent in _components)
            {
                itemComponent.OnDespawn();
            }
        }

        private void FixedUpdate()
        {
            if (!_isActive) return;
            if (AutoDespawn)
            {
                _timer += Time.fixedDeltaTime;
                if (_timer > LifeTime)
                {
                    _isActive = false;
                    LeanPool.Despawn(this);
                }
            }
        }

        public void OnPick()
        {
            if (!_isActive) return;
            int slotId = GameData.Instance.Pack.TryAddItem(_itemData);
            if (slotId != -1)
            {
                GameEvent.Instance.AddItemDataEvent.RaiseEvent(slotId);
                DespawnItem();
            }
        }

        public void Init(ItemData itemData)
        {
            _itemData = itemData;
            // 设置sprite render
            SpriteRenderer.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
        }

        private void DespawnItem()
        {
            if (!_isActive) return;
            _isActive = false;
            LeanPool.Despawn(this);
        }

        public void OnUse()
        {
            // transform.position.do
        }
    }
}