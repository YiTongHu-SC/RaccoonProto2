using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public ItemType ItemType;
        [SerializeField] private Button LeftButton;
        [SerializeField] private Button RightButton;
        private List<ItemSlot> ItemSlots { get; set; }
        private List<ItemIcon> ItemIcons { get; set; }
        private List<int> ItemIds { get; set; }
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
        }

        private void Start()
        {
            InitSlots();
            RefreshItemIcons();
            CloseSlotHighlight();
            RefreshSlotsPrice();
        }

        private void InitSlots()
        {
            _indexDelta = ItemSlots.Count;
            _indexLeft = 0;
            _indexRight = _indexLeft + _indexDelta;
            switch (ItemType)
            {
                case ItemType.Crop:
                    ItemIds = GameData.Instance.ItemDataManager.CropIDs;
                    break;
                case ItemType.Building:
                    ItemIds = GameData.Instance.ItemDataManager.BuildingIDs;
                    break;
            }

            _maxIndex = ItemIds.Count / _indexDelta * _indexDelta + _indexDelta;
        }

        /// <summary>
        /// 刷新Slots
        /// </summary>
        public void RefreshItemIcons()
        {
            // 刷新按钮
            var unlockedNum = ItemType switch
            {
                ItemType.Building => GameData.Instance.GameProcessManager.UnlockedBuildingNum,
                ItemType.Crop => GameData.Instance.GameProcessManager.UnlockedCropNum,
                _ => 0
            };

            RightButton.interactable = _indexRight != _maxIndex && _indexRight < unlockedNum;
            LeftButton.interactable = _indexLeft != 0;

            // 刷新Icon
            foreach (var itemSlot in ItemSlots)
            {
                itemSlot.ClearItem();
            }

            ItemIcons.Clear();
            int num = Mathf.Min(_indexRight, ItemIds.Count);
            int current = 0;
            for (int i = _indexLeft; i < num; i++)
            {
                int itemId = ItemIds[i];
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

        public void RefreshSlotsPrice()
        {
            foreach (var itemIcon in ItemIcons)
            {
                itemIcon.RefreshPrice();
            }
        }

        public void TurnLeft()
        {
            if (_indexLeft == 0) return;
            GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
            _indexLeft += _maxIndex;
            _indexLeft -= _indexDelta;
            _indexLeft -= (_indexLeft / _maxIndex) * _maxIndex;
            _indexRight = _indexLeft + _indexDelta;
            RefreshItemIcons();
        }

        public void TurnRight()
        {
            var unlockedNum = ItemType switch
            {
                ItemType.Building => GameData.Instance.GameProcessManager.UnlockedBuildingNum,
                ItemType.Crop => GameData.Instance.GameProcessManager.UnlockedCropNum,
                _ => 0
            };

            if (_indexRight == _maxIndex || _indexRight >= unlockedNum) return;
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

        public void SelectItem(int index)
        {
            if (index < ItemIcons.Count)
            {
                ItemIcons[index].OnChooseItem();
            }
        }
    }
}