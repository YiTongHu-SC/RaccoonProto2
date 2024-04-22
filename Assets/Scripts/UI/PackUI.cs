using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Events;

namespace UI
{
    public class PackUI : MonoBehaviour
    {
        [SerializeField] private RectTransform ItemSocket;
        private List<ItemSlotUI> _slots;
        private Dictionary<int, ItemIcon> _itemIcons;
        public RectTransform ItemSocketTrans => ItemSocket;

        private void Awake()
        {
            // 生成slot
            _slots = new List<ItemSlotUI>();
            _itemIcons = new Dictionary<int, ItemIcon>();
        }

        private void Start()
        {
            for (int i = 0; i < GameConfig.Instance.MaxSlots; i++)
            {
                var slot = LeanPool.Spawn(GameData.Instance.ItemSlotGo, this.transform);
                slot.SlotID = i;
                slot.ItemSlot = GameData.Instance.GetSlotData(i);
                _slots.Add(slot);
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised += OnAddItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised -= OnAddItem;
        }

        private void OnAddItem(int slotId)
        {
            if (_itemIcons.ContainsKey(slotId))
            {
                _itemIcons[slotId].SetNum(GameData.Instance.PackData[slotId].Num);
            }
            else
            {
                var icon = LeanPool.Spawn(GameData.Instance.ItemIconGo, ItemSocket);
                icon.Init(GameData.Instance.GetSlotData(slotId), _slots[slotId]);
                AddIcon(icon);
            }
        }

        public void AddIcon(ItemIcon icon)
        {
            _itemIcons.Add(icon.CurrentSlot.SlotID, icon);
        }

        public void RemoveIcon(int slotId)
        {
            _itemIcons.Remove(slotId);
        }

        public ItemSlotUI GetSlot(int slotId)
        {
            return _slots[slotId];
        }

        public ItemIcon SpawnItemIcon()
        {
            return LeanPool.Spawn(GameData.Instance.ItemIconGo, ItemSocketTrans);
        }
    }
}