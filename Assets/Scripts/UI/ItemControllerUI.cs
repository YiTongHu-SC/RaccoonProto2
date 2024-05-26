using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public Transform Socket;
        [SerializeField] public ItemType ItemType;
        public List<ItemIcon> ItemIcons { get; private set; }
        protected GameUI GameUI { get; private set; }
        public int CurrentSelectItem { get; private set; }

        private void Awake()
        {
            ItemIcons = new List<ItemIcon>();
            GameUI = GetComponentInParent<GameUI>();
        }

        protected virtual void Start()
        {
            AddItemIcons();
        }

        protected virtual void AddItemIcons()
        {
            List<int> itemids = new List<int>();
            switch (ItemType)
            {
                case ItemType.Land:
                    itemids = GameData.Instance.ItemDataManager.LandIDs;
                    break;
                case ItemType.Crop:
                    itemids = GameData.Instance.ItemDataManager.CropIDs;
                    break;
                case ItemType.Building:
                    itemids = GameData.Instance.ItemDataManager.BuildingIDs;
                    break;
            }

            foreach (var itemid in itemids)
            {
                var itemIcon = GameData.Instance.SpawnItemIcon(Socket, ItemType);
                itemIcon.SetItemData(itemid);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                ItemIcons.Add(itemIcon);
            }

            CurrentSelectItem = ItemIcons[0].ItemID;
        }

        private void Update()
        {
            foreach (var itemIcon in ItemIcons)
            {
                var num = 0;
                if (GameData.Instance.AllItemNum.ContainsKey(itemIcon.ItemID))
                {
                    num = GameData.Instance.AllItemNum[itemIcon.ItemID];
                }

                itemIcon.SetItemNum(num);
            }
        }

        public virtual void GetCard()
        {
            switch (ItemType)
            {
                case ItemType.Land:
                    Debug.Log("Get Random Land");
                    GameData.Instance.GetRandomLand();
                    break;
                case ItemType.Building:
                    Debug.Log("Get Random Res");
                    GameData.Instance.GetRandomBuilding();
                    break;
                case ItemType.Crop:
                    Debug.Log("Get Random Building");
                    GameData.Instance.GetRandomCrop();
                    break;
            }
        }

        public virtual void SellCard()
        {
            Debug.Log("SellCard");
            GameData.Instance.SellItem(CurrentSelectItem);
        }

        public void SelectItem(int itemID)
        {
            CurrentSelectItem = itemID;
            foreach (var icon in ItemIcons)
            {
                icon.SetSelectIcon(icon.ItemID == CurrentSelectItem);
            }
        }
    }
}