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
        [SerializeField] private TextMeshProUGUI PriceText;
        private Material _material;
        private Button _button;
        private static readonly int GhostBlend = Shader.PropertyToID("_GhostBlend");
        private ItemSlot Slot { get; set; }
        private CardData CardData { get; set; }
        private GameUI GameUI { get; set; }
        private ItemControllerUI Owner { get; set; }
        public int ItemID => ItemData.ItemID;
        private ItemData ItemData => CardData.ItemData;
        private ItemType ItemType => ItemData.ItemType;
        private int Value => ItemData.Value;

        public virtual void Awake()
        {
            _button = GetComponentInChildren<Button>();
            _material = Instantiate(IconImage.material);
            IconImage.material = _material;
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnChooseItem);
            GameEvent.Instance.ItemUnlockEvent.EventRaised += OnUnlockItem;
        }


        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnChooseItem);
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
            PriceText.text = Value.ToString();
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
        }

        public void OnDespawn()
        {
            transform.SetParent(null);
        }

        public virtual void OnChooseItem()
        {
            switch (ItemType)
            {
                case ItemType.Land:
                case ItemType.Building:
                case ItemType.Crop:
                    GameUI.SetPlaceItem(this.CardData, PlaceMode.Multi, Value);
                    Owner.CloseSlotHighlight();
                    Slot.SetHighlight(true);
                    break;
            }
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            Debug.Log($"SetUnlock {ItemID}:{unlockStatus}");
            _material.SetFloat(GhostBlend, unlockStatus == ItemUnlockStatus.Unlock ? 0 : 1);
        }

        private void OnUnlockItem(int itemID)
        {
            if (itemID == ItemID)
            {
                SetUnlock(ItemUnlockStatus.Unlock);
            }
        }
    }
}