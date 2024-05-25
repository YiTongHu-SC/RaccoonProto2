using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public Transform Socket;
        public List<ItemIcon> ItemIcons { get; private set; }
        protected GameUI GameUI { get; private set; }
        public int CurrentSelectItem { get; private set; }
        public ItemType ItemType { get; set; }

        private void Awake()
        {
            ItemIcons = new List<ItemIcon>();
            GameUI = GetComponentInParent<GameUI>();
        }

        protected virtual void Start()
        {
            AddItemIcons();
            CurrentSelectItem = ItemIcons[0].ItemID;
        }

        protected virtual void AddItemIcons()
        {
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
                case ItemType.Res:
                    Debug.Log("Get Random Res");
                    GameData.Instance.GetRandomRes();
                    break;
                case ItemType.Building:
                    Debug.Log("Get Random Building");
                    GameData.Instance.GetRandomBuilding();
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