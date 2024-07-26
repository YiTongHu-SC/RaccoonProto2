using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class ItemControllerUI : MonoBehaviour
    {
        [SerializeField] public Transform Socket;
        [SerializeField] public ItemType ItemType;
        private List<ItemSlot> ItemSlots { get; set; }
        private List<ItemIcon> ItemIcons { get; set; }
        private GameUI GameUI { get; set; }
        private int CurrentSelectItem { get; set; }

        private void Awake()
        {
            ItemIcons = new List<ItemIcon>();
            GameUI = GetComponentInParent<GameUI>();
            ItemSlots = GetComponentsInChildren<ItemSlot>().ToList();
        }

        private void Start()
        {
            GameUI.RegisterController(this);
            AddItemIcons();
        }

        private void AddItemIcons()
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
                    itemids = GameData.Instance.ItemDataManager.LandIDs;
                    itemids.AddRange(GameData.Instance.ItemDataManager.BuildingIDs);
                    break;
            }

            int num = Mathf.Min(ItemSlots.Count, itemids.Count);
            for (int i = 0; i < num; i++)
            {
                int itemId = itemids[i];
                var itemIcon = GameData.Instance.SpawnItemIcon(ItemType);
                itemIcon.SetItem(itemId);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                itemIcon.SetUnlock(GameData.Instance.GameProcessManager.GetItemStatus(itemId));
                ItemSlots[i].SetItem(itemIcon);
                ItemIcons.Add(itemIcon);
            }

            CurrentSelectItem = ItemIcons[0].ItemID;
        }

        public void CloseSlotHighlight()
        {
            foreach (var itemSlot in ItemSlots)
            {
                itemSlot.SetHighlight(false);
            }
        }

        public void RefreshSlotPrice()
        {
            foreach (var itemIcon in ItemIcons)
            {
                itemIcon.RefreshPrice();
            }
        }
    }
}