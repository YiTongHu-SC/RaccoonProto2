using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameCardRecord
    {
        private CardPriceData _cardPriceData;
        public Dictionary<int, int> ItemCounts = new();

        public GameCardRecord(CardPriceData data)
        {
            _cardPriceData = data;
        }

        public void Init()
        {
            foreach (var itemId in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                ItemCounts.Add(itemId, 0);
            }
        }

        public void UpdateCardNum(int itemId)
        {
            if (ItemCounts.ContainsKey(itemId))
            {
                ItemCounts[itemId] += 1;
            }
        }

        public int GetPrice(int itemID)
        {
            var itemData = GameData.Instance.ItemDataManager.GetItemData(itemID);
            return GetPrice(itemData);
        }

        public int GetPrice(ItemData itemData)
        {
            var num = 0;

            switch (itemData.ItemType)
            {
                case ItemType.Building:
                    if (itemData.ItemID == GameConfig.Instance.LandID) // 地块单独处理
                    {
                        num = ItemCounts[itemData.ItemID];
                        var growLand = _cardPriceData.LandPriceGrow;
                        return Mathf.FloorToInt(itemData.Value * Mathf.Pow(growLand, num));
                    }
                    else
                    {
                        var grow = 1;
                        num = ItemCounts[itemData.ItemID] +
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

                        return itemData.Value + grow * num * (num + 1) / 2;
                    }

                    break;
                case ItemType.Crop:
                    return itemData.Value;
                    break;
                case ItemType.CardPack:
                    return itemData.Value;
                    break;
            }

            return 99;
        }
    }
}