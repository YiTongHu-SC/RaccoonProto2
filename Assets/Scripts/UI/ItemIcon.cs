using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] protected Image IconImage;
        [SerializeField] private Color UnlockColor;
        private CoinsCostUI _costUI;
        private Animator _animator;
        private Material _unlockMaterial;
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        private ItemSlot Slot { get; set; }
        private CardData CardData { get; set; }
        private GameUI GameUI { get; set; }
        private ItemControllerUI Owner { get; set; }
        public int ItemID => ItemData.ItemID;
        private ItemData ItemData => CardData.ItemData;
        private ItemType ItemType => ItemData.ItemType;
        private int Cost => GameData.Instance.GameCardRecord.GetPrice(ItemData);
        private ItemUnlockStatus _unlockStatus;
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        private DetailUI _detailUI;
        private bool IsAlive { get; set; }

        public virtual void Awake()
        {
            _unlockMaterial = Instantiate(IconImage.material);
            IconImage.material = _unlockMaterial;
            _animator = GetComponentInChildren<Animator>();
            _costUI = GetComponentInChildren<CoinsCostUI>();
        }

        private void OnEnable()
        {
            GameEvent.Instance.ItemUnlockEvent.EventRaised += OnUnlockItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ItemUnlockEvent.EventRaised -= OnUnlockItem;
        }

        public void SetSlot(ItemSlot slot)
        {
            Slot = slot;
        }

        public void SetItem(int itemId)
        {
            CardData = GameData.Instance.ItemDataManager.GetCardData(itemId);
            IconImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(ItemID);
            RefreshPrice();
        }

        public void SetGameUI(GameUI gameUI)
        {
            GameUI = gameUI;
        }

        public void SetOwner(ItemControllerUI controller)
        {
            Owner = controller;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            _unlockStatus = ItemUnlockStatus.Locked;
        }

        public void OnDespawn()
        {
            IsAlive = false;
            transform.SetParent(null);
        }

        public virtual void OnChooseItem()
        {
            if (_unlockStatus == ItemUnlockStatus.Locked)
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("未解锁");
                return;
            }
            else if (ItemData.IsUnique && GameData.Instance.ItemCount.ContainsKey(ItemID))
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("已建造");
                return;
            }

            switch (ItemType)
            {
                case ItemType.Building:
                    GameUI.PlaceItem(CardData, PlaceMode.Once, Cost);
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Building);
                    break;
                case ItemType.Crop:
                    GameUI.PlaceItem(CardData, PlaceMode.Multi, Cost);
                    GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Crop);
                    break;
            }

            GameUI.RefreshItemSlot();
            Slot.SetHighlight(true);
            _animator.SetTrigger(Bounce);
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }

        public void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            Debug.Log($"SetUnlock {ItemID}:{unlockStatus}");
            _unlockStatus = unlockStatus;
            _unlockMaterial.SetColor(Color1,
                _unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
            _costUI.gameObject.SetActive(_unlockStatus == ItemUnlockStatus.Unlock);
            RefreshPrice();
        }

        private void OnUnlockItem(int itemID)
        {
            if (itemID == ItemID)
            {
                SetUnlock(ItemUnlockStatus.Unlock);
            }
        }

        public void RefreshPrice()
        {
            if (ItemData.IsUnique && GameData.Instance.ItemCount.ContainsKey(ItemID))
            {
                _costUI.gameObject.SetActive(false);
            }
            else if (_unlockStatus == ItemUnlockStatus.Locked)
            {
                _costUI.gameObject.SetActive(false);
            }
            else if (_unlockStatus == ItemUnlockStatus.Unlock)
            {
                _costUI.gameObject.SetActive(true);
                _costUI.SetCoins(Cost);
            }
        }

        public void ShowDetail()
        {
            if (_unlockStatus == ItemUnlockStatus.Locked) return;
            switch (ItemType)
            {
                case ItemType.Crop:
                    if (!_detailUI || !_detailUI.IsAlive)
                    {
                        _detailUI = GameData.Instance.SpawnCropDetail();
                    }

                    _detailUI.SetItem(ItemData);
                    break;
                case ItemType.Building:
                    if (!_detailUI || !_detailUI.IsAlive)
                    {
                        _detailUI = GameData.Instance.SpawnBuildingDetail();
                    }

                    _detailUI.SetItem(ItemData);
                    break;
            }
        }

        public void CloseDetail()
        {
            if (_detailUI)
            {
                _detailUI.KillSelf();
            }
        }
    }
}