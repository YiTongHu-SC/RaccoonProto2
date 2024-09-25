using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public Transform Socket;
        [SerializeField] public ItemType ItemType;
        private List<ItemSlot> ItemSlots { get; set; }
        private List<ItemIcon> ItemIcons { get; set; }
        private List<int> _itemIds;
        private GameUI GameUI { get; set; }
        private int _indexLeft;
        private int _indexRight;
        private int _indexDelta;
        private int _maxIndex;

        private void Awake()
        {
            GameUI = GetComponentInParent<GameUI>();
            ItemIcons = new List<ItemIcon>();
            ItemSlots = GetComponentsInChildren<ItemSlot>().ToList();
            _itemIds = new List<int>();
        }

        private void Start()
        {
            GameUI.RegisterController(this);
            InitSlots();
            RefreshItemIcons();
            CloseSlotHighlight();
            RefreshSlotPrice();
        }

        private void InitSlots()
        {
            _indexDelta = ItemSlots.Count;
            _indexLeft = 0;
            _indexRight = _indexLeft + _indexDelta;
            switch (ItemType)
            {
                case ItemType.Crop:
                    _itemIds.AddRange(GameData.Instance.ItemDataManager.CropIDs);
                    break;
                case ItemType.Building:
                    _itemIds.AddRange(GameData.Instance.ItemDataManager.BuildingIDs);
                    break;
            }

            _maxIndex = _itemIds.Count / _indexDelta * _indexDelta + _indexDelta;
        }

        private void RefreshItemIcons()
        {
            foreach (var itemSlot in ItemSlots)
            {
                itemSlot.ClearItem();
            }

            ItemIcons.Clear();
            int num = Mathf.Min(_indexRight, _itemIds.Count);
            int current = 0;
            for (int i = _indexLeft; i < num; i++)
            {
                int itemId = _itemIds[i];
                var itemIcon = GameData.Instance.SpawnItemIcon();
                itemIcon.SetItem(itemId);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                itemIcon.SetUnlock(GameData.Instance.GameProcessManager.GetItemStatus(itemId));
                ItemSlots[current].SetItem(itemIcon);
                ItemIcons.Add(itemIcon);
                current++;
            }
        }

        public void CloseSlotHighlight()
        {
            foreach (var itemSlot in ItemSlots)
            {
                itemSlot.SetHighlight(false);
            }
        }

        public void RefreshSlotPrice()
        {
            foreach (var itemIcon in ItemIcons)
            {
                itemIcon.RefreshPrice();
            }
        }

        public void TurnLeft()
        {
            GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
            _indexLeft += _maxIndex;
            _indexLeft -= _indexDelta;
            _indexLeft -= (_indexLeft / _maxIndex) * _maxIndex;
            _indexRight = _indexLeft + _indexDelta;
            RefreshItemIcons();
        }

        public void TurnRight()
        {
            GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
            _indexLeft += _indexDelta;
            _indexLeft -= (_indexLeft / _maxIndex) * _maxIndex;
            _indexRight = _indexLeft + _indexDelta;
            RefreshItemIcons();
        }

        public void ResetIndex()
        {
            GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
            _indexLeft = 0;
            _indexRight = _indexLeft + _indexDelta;
            RefreshItemIcons();
        }
    }
}