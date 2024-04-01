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
    public class PackUnit
    {
        public bool HasItem;
        public ItemSlot Socket;
        public ItemData HoldItem;
    }

    public class PackUI : MonoBehaviour
    {
        private List<ItemSlot> _initSlots;
        private List<PackUnit> _packUnits;

        private void Awake()
        {
            _packUnits = new List<PackUnit>();
            for (int i = 0; i < GameData.Instance.MaxSlots; i++)
            {
                LeanPool.Spawn(GameData.Instance.ItemSlot, this.transform);
            }

            _initSlots = GetComponentsInChildren<ItemSlot>().ToList();
        }

        private void Start()
        {
            foreach (var socket in _initSlots)
            {
                _packUnits.Add(new PackUnit()
                {
                    HasItem = false,
                    Socket = socket,
                    HoldItem = new ItemData(),
                });
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised += AddItem;
        }

        private void OnDisable()
        {
            GameEvent.Instance.AddItemDataEvent.EventRaised -= AddItem;
        }

        private void AddItem(int itemID)
        {
            foreach (var pack in _packUnits)
            {
                if (!pack.HasItem)
                {
                    pack.HoldItem = GameData.Instance.GetItemData(itemID);
                    pack.HasItem = true;
                    var icon = LeanPool.Spawn(GameData.Instance.ItemIcon, pack.Socket.transform);
                    icon.Init(GameData.Instance.GetItemData(itemID));
                    break;
                }
            }
        }
    }
}