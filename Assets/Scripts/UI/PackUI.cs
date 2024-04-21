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
        private List<ItemSlotUI> _slots;
        private Dictionary<int, ItemIcon> _itemIcons;
        private ShowInfoUI _showInfoUI;

        private void Awake()
        {
            // 生成slot
            _slots = new List<ItemSlotUI>();
            _itemIcons = new Dictionary<int, ItemIcon>();
            _showInfoUI = GetComponentInParent<ShowInfoUI>();
        }

        private void Start()
        {
            for (int i = 0; i < GameConfig.Instance.MaxSlots; i++)
            {
                var slot = LeanPool.Spawn(GameData.Instance.ItemSlotGo, this.transform);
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
                var icon = LeanPool.Spawn(GameData.Instance.ItemIconGo, _slots[slotId].Socket);
                icon.Init(GameData.Instance.PackData[slotId].HoldItem);
                icon.SetOwner(_showInfoUI);
                _itemIcons.Add(slotId, icon);
            }
        }
    }
}