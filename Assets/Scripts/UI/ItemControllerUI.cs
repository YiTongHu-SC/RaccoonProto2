using System.Collections.Generic;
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

        private void Awake()
        {
            ItemIcons = new List<ItemIcon>();
            GameUI = GetComponentInParent<GameUI>();
        }

        private void Start()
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
            Debug.Log("GetCard");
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