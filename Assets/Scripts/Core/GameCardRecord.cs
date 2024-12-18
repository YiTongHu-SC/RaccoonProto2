using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameCardRecord
    {
        private CardPriceData _cardPriceData;
        public Dictionary<int, int> BuildingCounts = new();

        public GameCardRecord(CardPriceData data)
        {
            _cardPriceData = data;
        }

        public void Init()
        {
            foreach (var itemId in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                BuildingCounts.TryAdd(itemId, 0);
                BuildingCounts[itemId] = 0;
            }
        }

        public void AddBuilding(int itemId)
        {
            if (BuildingCounts.ContainsKey(itemId))
            {
                BuildingCounts[itemId] += 1;
            }
        }

        public void RemoveBuilding(int itemId)
        {
            if (BuildingCounts.ContainsKey(itemId))
            {
                BuildingCounts[itemId] -= 1;
                if (BuildingCounts[itemId] < 0)
                {
                    BuildingCounts[itemId] = 0;
                }
            }
        }

        public long GetPrice(int itemID)
        {
            var itemData = GameData.Instance.ItemDataManager.GetItemData(itemID);
            return GetPrice(itemData);
        }

        public long GetPrice(ItemData itemData)
        {
            var num = 0;
            long price = 0;
            switch (itemData.ItemType)
            {
                case ItemType.Building:
                    if (itemData.ItemID == GameConfig.Instance.LandID) // 地块单独处理
                    {
                        num = BuildingCounts[itemData.ItemID];
                        price = Convert.ToInt64(Mathf.Pow(_cardPriceData.LandPriceGrow, num) * itemData.Value);
                    }
                    else
                    {
                        var grow = 1f;
                        num = BuildingCounts[itemData.ItemID] +
                              GameData.Instance.ItemDataManager.BuildingIndex[itemData.ItemID] /
                              _cardPriceData.BaseGrowNum;
                        switch (itemData.Quality)
                        {
                            case ItemQuality.Common:
                                grow = _cardPriceData.BuildingPriceGrowCommon;
                                break;
                            case ItemQuality.UnCommon:
                                grow = _cardPriceData.BuildingPriceGrowUnCommon;
                                break;
                            case ItemQuality.Rare:
                                grow = _cardPriceData.BuildingPriceGrowRare;
                                break;
                        }
                        price = Convert.ToInt64(Mathf.Pow(grow, num) * itemData.Value);
                    }

                    return RaccoonMath.KeepSignificantDigits(price);

                    break;
                case ItemType.Crop:
                    return itemData.Value;
                    break;
                case ItemType.CardPack:
                    return itemData.Value;
                    break;
            }

            return 999;
        }

        public int GetSavingData()
        {
            return BuildingCounts[GameConfig.Instance.LandID];
        }

        public void LoadSavingData(int num)
        {
            if (!BuildingCounts.TryAdd(GameConfig.Instance.LandID, num))
            {
                BuildingCounts[GameConfig.Instance.LandID] = num;
            }
        }
    }
}