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
        private Dictionary<int, ItemStatusData> CropStatusData { get; set; }

        public void Init()
        {
            CropStatusData = new Dictionary<int, ItemStatusData>();
            foreach (var cropID in GameData.Instance.ItemDataManager.CropIDs)
            {
                CropStatusData.Add(cropID, new ItemStatusData()
                {
                    ItemID = cropID,
                    UnlockStatus = ItemUnlockStatus.Locked
                });
            }

            foreach (var crop in GameConfig.Instance.InitUnlockCrops)
            {
                UnlockCrop(crop);
            }
        }

        public void UnlockCrop(int cropID)
        {
            if (CropStatusData.TryGetValue(cropID, out var value))
            {
                value.UnlockStatus = ItemUnlockStatus.Unlock;
                GameEvent.Instance.ItemUnlockEvent.RaiseEvent(cropID);
            }
        }

        public ItemUnlockStatus GetItemStatus(int cropID)
        {
            return CropStatusData.TryGetValue(cropID, out var value) ? value.UnlockStatus : ItemUnlockStatus.Locked;
        }
    }
}