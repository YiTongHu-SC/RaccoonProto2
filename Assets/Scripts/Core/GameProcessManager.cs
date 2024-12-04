using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum ItemUnlockStatus
    {
        Locked,
        Unlocked
    }

    public class ItemStatusData
    {
        public int ItemID;
        public ItemUnlockStatus UnlockStatus;
    }

    public class GameProcessManager
    {
        public int UnlockedCropNum { get; private set; }
        public int UnlockedBuildingNum { get; private set; }
        public Dictionary<int, ItemStatusData> ItemStatusData { get; private set; }
        public int TotalItemNum { get; private set; }
        public int TotalAnimals { get; private set; }

        public void Init()
        {
            ItemStatusData = new Dictionary<int, ItemStatusData>();
            foreach (var cropID in GameData.Instance.ItemDataManager.CropIDs)
            {
                ItemStatusData.Add(cropID, new ItemStatusData()
                {
                    ItemID = cropID,
                    UnlockStatus = ItemUnlockStatus.Locked
                });
            }

            foreach (var buildID in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                ItemStatusData.Add(buildID, new ItemStatusData()
                {
                    ItemID = buildID,
                    UnlockStatus = ItemUnlockStatus.Locked
                });
            }

            TotalItemNum = GameData.Instance.ItemDataManager.CropIDs.Count +
                           GameData.Instance.ItemDataManager.BuildingIDs.Count;
            UnlockedCropNum = 0;
            UnlockedBuildingNum = 0;
            TotalAnimals = 0;
        }

        public void UnlockInitItems()
        {
            foreach (var itemID in GameConfig.Instance.InitUnlock)
            {
                UnlockItem(itemID);
            }
        }

        public void UnlockItem(int itemID)
        {
            if (ItemStatusData.TryGetValue(itemID, out var value))
            {
                if (value.UnlockStatus == ItemUnlockStatus.Unlocked) return;
                value.UnlockStatus = ItemUnlockStatus.Unlocked;
                GameEvent.Instance.ItemUnlockEvent.RaiseEvent(itemID);
                var itemData = GameData.Instance.ItemDataManager.GetItemData(itemID);
                switch (itemData.ItemType)
                {
                    case ItemType.Building:
                        UnlockedBuildingNum += 1;
                        GameData.Instance.RandomCardPoolCommon.RefreshBuildings();
                        GameEvent.Instance.UpdateBuildingsEvent.RaiseEvent(UnlockedBuildingNum);
                        break;
                    case ItemType.Crop:
                        UnlockedCropNum += 1;
                        break;
                }

                GameData.Instance.GameUI.RefreshItemSlot();
                GameEvent.Instance.UpdateUnLockItemsEvent.RaiseEvent(UnlockedBuildingNum + UnlockedCropNum);
            }
        }

        public ItemUnlockStatus GetItemStatus(int itemId)
        {
            return ItemStatusData.TryGetValue(itemId, out var value) ? value.UnlockStatus : ItemUnlockStatus.Locked;
        }

        public void DebugUnlockAllBuildings()
        {
            foreach (var building in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                UnlockItem(building);
            }
        }

        public void DebugUnlockAllCrops()
        {
            foreach (var itemid in GameData.Instance.ItemDataManager.CropIDs)
            {
                UnlockItem(itemid);
            }
        }

        public void AddAnimalCount()
        {
            TotalAnimals += 1;
            GameEvent.Instance.UpdateCollectAnimalsEvent.RaiseEvent(TotalAnimals);
        }

        public void RemoveAnimalCount()
        {
            TotalAnimals -= 1;
        }
    }
}