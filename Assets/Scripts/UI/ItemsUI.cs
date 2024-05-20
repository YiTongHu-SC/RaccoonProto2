using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemsUI : MonoBehaviour
    {
        [SerializeField] private Transform Socket;
        private List<ItemIcon> _itemIcons;
        private GameUI _gameUI;

        private void Awake()
        {
            _itemIcons = new List<ItemIcon>();
            _gameUI = GetComponentInParent<GameUI>();
        }

        private void Start()
        {
            AddItemIcons();
        }

        private void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                var item = GameData.Instance.SpawnItemIcon(Socket);
                item.SetItemData(itemID);
                item.SetGameUI(_gameUI);
                _itemIcons.Add(item);
            }
        }

        private void Update()
        {
            foreach (var itemIcon in _itemIcons)
            {
                itemIcon.SetItemNum(GameData.Instance.AllItemNum[itemIcon.ItemID]);
            }
        }
    }
}