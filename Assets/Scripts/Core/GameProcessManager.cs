using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum ItemUnlockStatus
    {
        Locked,
        Unlock
    }

    public class ItemStatusData
    {
        public int ItemID;
        public ItemUnlockStatus UnlockStatus;
    }

    public class GameProcessManager
    {
        public Dictionary<int, ItemStatusData> ItemStatusData { get; private set; }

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

            foreach (var landID in GameData.Instance.ItemDataManager.LandIDs)
            {
                ItemStatusData.Add(landID, new ItemStatusData()
                {
                    ItemID = landID,
                    UnlockStatus = ItemUnlockStatus.Locked
                });
            }
        }

        public void UnlockInitItems()
        {
            foreach (var itemID in GameConfig.Instance.InitUnlock)
            {
                UnlockItem(itemID);
            }
            // DebugUnlockAllBuildings();
        }

        public void UnlockItem(int itemID)
        {
            if (ItemStatusData.TryGetValue(itemID, out var value))
            {
                value.UnlockStatus = ItemUnlockStatus.Unlock;
                GameEvent.Instance.ItemUnlockEvent.RaiseEvent(itemID);
                if (GameData.Instance.ItemDataManager.GetItemData(itemID).ItemType == ItemType.Building)
                {
                    GameData.Instance.RandomCardPoolCommon.RefreshBuildings();
                }
            }
        }

        public ItemUnlockStatus GetItemStatus(int cropID)
        {
            return ItemStatusData.TryGetValue(cropID, out var value) ? value.UnlockStatus : ItemUnlockStatus.Locked;
        }

        private void DebugUnlockAllBuildings()
        {
            foreach (var building in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                UnlockItem(building);
            }

            foreach (var land in GameData.Instance.ItemDataManager.LandIDs)
            {
                UnlockItem(land);
            }
        }

        public int GetUnlockBuildingNum()
        {
            int count = 0;
            foreach (var building in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                if (ItemStatusData[building].UnlockStatus == ItemUnlockStatus.Unlock)
                {
                    count += 1;
                }
            }

            return count;
        }
    }
}