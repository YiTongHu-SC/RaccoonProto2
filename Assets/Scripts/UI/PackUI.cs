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
        private List<SlotUI> _slots;
        public RectTransform ItemSocketTrans => ItemSocket;

        private void Awake()
        {
            // 生成slot
            _slots = new List<SlotUI>();
        }

        private void Start()
        {
            GameData.Instance.ItemSocket = ItemSocket;
            for (int i = 0; i < GameConfig.Instance.MaxSlots; i++)
            {
                var slot = LeanPool.Spawn(GameData.Instance.SlotUIGo, this.transform);
                slot.Init(i);
                _slots.Add(slot);
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised += SetItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised -= SetItem;
        }

        private void SetItem(int slotId)
        {
            if (_slots[slotId].IsHoldItem)
            {
                _slots[slotId].CurrentIcon.ResetData(GameData.Instance.Pack.GetSlot(slotId));
            }
            else
            {
                _slots[slotId].IsHoldItem = true;
                _slots[slotId].CurrentIcon = GameData.Instance.SpawnItemIcon();
                _slots[slotId].CurrentIcon.Init(GameData.Instance.Pack.GetSlot(slotId), _slots[slotId]);
            }
        }

        public void RemoveSlotIcon(int slotId)
        {
            _slots[slotId].IsHoldItem = false;
            _slots[slotId].CurrentIcon.DespawnSelf();
            GameData.Instance.Pack.RemoveAt(slotId);
        }

        public void SetSlotIcon(int slotId, ItemData itemData, int num = 1)
        {
            GameData.Instance.Pack.TryAddItemAt(slotId, itemData, num);
            _slots[slotId].IsHoldItem = true;
            _slots[slotId].CurrentIcon = GameData.Instance.SpawnItemIcon();
            _slots[slotId].CurrentIcon.Init(GameData.Instance.Pack.GetSlot(slotId), _slots[slotId]);
        }
    }
}