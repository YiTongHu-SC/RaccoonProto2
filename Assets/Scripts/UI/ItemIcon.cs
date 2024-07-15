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

        private ItemSlot Slot { get; set; }
        private Button _button;
        private CardData CardData { get; set; }

        private GameUI GameUI { get; set; }

        private ItemControllerUI Owner { get; set; }
        public int ItemID => ItemData.ItemID;
        private ItemData ItemData { get; set; }
        private ItemType ItemType => ItemData.ItemType;
        private int Value => ItemData.Value;

        public virtual void Awake()
        {
            _button = GetComponentInChildren<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnChooseItem);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnChooseItem);
        }

        public void SetSlot(ItemSlot slot)
        {
            Slot = slot;
        }

        public void SetItem(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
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
                    GameUI.PlaceItem(this.CardData, PlaceMode.Multi, Value);
                    Owner.ResetIcons();
                    ShowHighlight(true);
                    break;
            }
        }

        public void ShowHighlight(bool show)
        {
            Slot.SetHighlight(show);
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }
    }
}