using System.Collections.Generic;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class GameCardRecord
    {
        private CardPriceData _cardPriceData;
        private readonly Dictionary<int, int> _purchaseBuildingNum = new();
        private readonly Dictionary<int, int> _purchaseLandNum = new();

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
                _purchaseBuildingNum.Add(itemId, 0);
            }
        }

        public void AddCardNum(int itemId)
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

        public int GetPrice(ItemData itemData)
        {
            switch (itemData.ItemType)
            {
                case ItemType.Land:
                    return itemData.Value;
                    break;
                case ItemType.Building:
                    return itemData.Value;
                    break;
            }

            return 99;
        }
    }
}