using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] protected Image IconImage;
        [SerializeField] private Color UnlockColor;
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] private GameObject CoinIcon;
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
        private CropDetail _cropDetail;
        private BuildingDetail _buildingDetail;

        public virtual void Awake()
        {
            _unlockMaterial = Instantiate(IconImage.material);
            IconImage.material = _unlockMaterial;
            _animator = GetComponentInChildren<Animator>();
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
            IconImage.sprite = GameData.Instance.ItemDataManager.GetSprite(ItemID);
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
            _unlockStatus = ItemUnlockStatus.Locked;
        }

        public void OnDespawn()
        {
            transform.SetParent(null);
        }

        public virtual void OnChooseItem()
        {
            if (_unlockStatus == ItemUnlockStatus.Locked)
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("未解锁");
                return;
            }

            switch (ItemType)
            {
                case ItemType.Land:
                case ItemType.Building:
                    GameUI.SetPlaceItem(CardData, PlaceMode.Once, Cost);
                    break;
                case ItemType.Crop:
                    GameUI.SetPlaceItem(CardData, PlaceMode.Multi, Cost);
                    break;
            }

            Owner.CloseSlotHighlight();
            Slot.SetHighlight(true);
            _animator.SetTrigger(Bounce);
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            Debug.Log($"SetUnlock {ItemID}:{unlockStatus}");
            _unlockStatus = unlockStatus;
            _unlockMaterial.SetColor(Color1,
                _unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
            PriceText.gameObject.SetActive(_unlockStatus == ItemUnlockStatus.Unlock);
            CoinIcon.SetActive(_unlockStatus == ItemUnlockStatus.Unlock);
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
            PriceText.text = Cost.ToString();
        }

        public void ShowDetail()
        {
            if (_unlockStatus == ItemUnlockStatus.Locked) return;
            switch (ItemType)
            {
                case ItemType.Crop:
                    if (!_cropDetail || !_cropDetail.IsAlive)
                    {
                        _cropDetail = GameData.Instance.SpawnCropDetail();
                    }

                    _cropDetail.SetItem(ItemData);
                    break;
                case ItemType.Building:
                case ItemType.Land:
                    if (!_buildingDetail || !_buildingDetail.IsAlive)
                    {
                        _buildingDetail = GameData.Instance.SpawnBuildingDetail();
                    }

                    _buildingDetail.SetItem(ItemData);
                    break;
            }
        }

        public void CloseDetail()
        {
            if (_cropDetail)
            {
                _cropDetail.KillSelf();
            }

            if (_buildingDetail)
            {
                _buildingDetail.KillSelf();
            }
        }
    }
}