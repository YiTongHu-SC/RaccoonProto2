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
        public int CurrentSelectItem { get; private set; }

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
                var itemIcon = GameData.Instance.SpawnResItemIcon(Socket);
                itemIcon.SetItemData(itemID);
                itemIcon.SetGameUI(_gameUI);
                itemIcon.SetOwner(this);
                _itemIcons.Add(itemIcon);
            }

            CurrentSelectItem = _itemIcons[0].ItemID;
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
            GameData.Instance.SellItem(CurrentSelectItem);
        }

        public void SelectItem(int itemID)
        {
            CurrentSelectItem = itemID;
            foreach (var icon in _itemIcons)
            {
                icon.SetSelectIcon(icon.ItemID == CurrentSelectItem);
            }
        }
    }
}