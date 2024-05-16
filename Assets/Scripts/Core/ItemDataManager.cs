using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Raccoon.Core
{
    [Serializable]
    public struct ItemData
    {
        public int ItemID;
        public string Name;
        public string Sprite;
        public string Description;
        public float Weight;
    }

    public class ItemDataManager
    {
        public List<int> ItemIDs { get; set; }
        private readonly Dictionary<int, ItemData> _itemDataDict;
        private readonly Dictionary<int, Sprite> _itemSpriteDict;
        private readonly Dictionary<int, float> _itemWeights;
        public Dictionary<int, ItemData> ItemDataDict => _itemDataDict;
        public Dictionary<int, float> ItemWeights => _itemWeights;

        public ItemDataManager()
        {
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _itemDataDict = new Dictionary<int, ItemData>();
            _itemWeights = new Dictionary<int, float>();
            ItemIDs = new List<int>();
        }

        public void Init()
        {
            // 加载道具表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/Item");
            var itemDataList = CSVSerializer.Deserialize<ItemData>(itemTableData.text);
            foreach (var itemData in itemDataList)
            {
                _itemDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.Sprite);
                _itemSpriteDict.Add(itemData.ItemID, sp);
            }

            ItemIDs = _itemDataDict.Keys.ToList();
            ItemIDs.Sort();
            float totalWeight = 0;
            foreach (var itemId in ItemIDs)
            {
                totalWeight += _itemDataDict[itemId].Weight;
                _itemWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in ItemIDs)
            {
                _itemWeights[itemId] /= totalWeight;
            }
        }

        public ItemData GetData(int itemId)
        {
            return ItemDataDict[itemId];
        }

        public Sprite GetSprite(int itemID)
        {
            return _itemSpriteDict[itemID];
        }
    }
}