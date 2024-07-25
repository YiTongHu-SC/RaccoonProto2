using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameCardRecord
    {
        private CardPriceData _cardPriceData;
        private readonly Dictionary<int, int> _purchaseBuildingNum = new();
        private readonly Dictionary<int, int> _purchaseLandNum = new();
        private int CurrentRefreshPrice { get; set; }

        public GameCardRecord(CardPriceData data)
        {
            _cardPriceData = data;
        }

        public void Init()
        {
            foreach (var itemId in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                _purchaseBuildingNum.Add(itemId, 0);
            }

            foreach (var itemId in GameData.Instance.ItemDataManager.LandIDs)
            {
                _purchaseLandNum.Add(itemId, 0);
            }

            ResetRefresh();
        }

        public void UpdateCardNum(int itemId)
        {
            if (_purchaseBuildingNum.ContainsKey(itemId))
            {
                _purchaseBuildingNum[itemId] += 1;
            }
            else if (_purchaseLandNum.ContainsKey(itemId))
            {
                _purchaseLandNum[itemId] += 1;
            }
        }

        public void UpdateRefresh()
        {
            CurrentRefreshPrice *= 2;
            CurrentRefreshPrice = Mathf.Clamp(CurrentRefreshPrice, 0, _cardPriceData.MaxShopRefreshPrice);
        }

        public void ResetRefresh()
        {
            CurrentRefreshPrice = _cardPriceData.ShopRefreshPrice;
        }

        public int GetPrice(ItemData itemData)
        {
            var num = 0;

            switch (itemData.ItemType)
            {
                case ItemType.Land:
                    num = _purchaseLandNum[itemData.ItemID];
                    var growLand = _cardPriceData.LandPriceGrow;
                    return Mathf.FloorToInt(itemData.Value * Mathf.Pow(growLand, num));
                    break;
                case ItemType.Building:
                    var grow = 1;
                    num = _purchaseBuildingNum[itemData.ItemID];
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
                    break;
            }

            return 99;
        }

        public int GetRefreshPrice()
        {
            return CurrentRefreshPrice;
        }
    }
}