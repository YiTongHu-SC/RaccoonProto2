using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ResItemsUI : MonoBehaviour
    {
        [SerializeField] private Transform Socket;
        private List<ResItemIcon> _itemIcons;
        private GameUI _gameUI;

        private void Awake()
        {
            _itemIcons = new List<ResItemIcon>();
            _gameUI = GetComponentInParent<GameUI>();
        }

        private void Start()
        {
            AddItemIcons();
        }

        private void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.ResIDs)
            {
                var item = GameData.Instance.SpawnResItemIcon(Socket);
                item.SetItemData(itemID);
                item.SetGameUI(_gameUI);
                _itemIcons.Add(item);
            }
        }

        private void Update()
        {
            foreach (var itemIcon in _itemIcons)
            {
                var num = 0;
                if (GameData.Instance.AllItemNum.ContainsKey(itemIcon.ItemID))
                {
                    num = GameData.Instance.AllItemNum[itemIcon.ItemID];
                }

                itemIcon.SetItemNum(num);
            }
        }

        public void SellItem()
        {
        }
    }
}