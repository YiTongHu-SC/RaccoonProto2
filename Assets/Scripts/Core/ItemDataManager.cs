using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Raccoon.Core
{
    [Serializable]
    public struct GameBuildingData
    {
        public int ItemID;
        public string Name;
        public string SpritePath;
        public string GameObjectPath;
        public string Description;
        public float Weight;
        public int Price;
    }

    [Serializable]
    public struct GameResData
    {
        public int ItemID;
        public string Name;
        public string SpritePath;
        public string GameObjectPath;
        public string Description;
        public float Weight;
        public int Price;
    }

    public class ItemDataManager
    {
        public List<int> BuildingIDs { get; set; }
        public List<int> ResIDs { get; set; }
        private readonly Dictionary<int, GameBuildingData> _gameBuildingDataDict;
        private readonly Dictionary<int, GameResData> _gameResDataDict;
        private readonly Dictionary<int, Sprite> _itemSpriteDict;
        private readonly Dictionary<int, GameObject> _itemGo;
        private readonly Dictionary<int, float> _itemWeights;
        public Dictionary<int, GameBuildingData> GameBuildingDataDict => _gameBuildingDataDict;
        public Dictionary<int, GameResData> GameResDataDict => _gameResDataDict;
        public Dictionary<int, float> ItemWeights => _itemWeights;

        public ItemDataManager()
        {
            _itemSpriteDict = new Dictionary<int, Sprite>();
            _gameBuildingDataDict = new Dictionary<int, GameBuildingData>();
            _gameResDataDict = new Dictionary<int, GameResData>();
            _itemWeights = new Dictionary<int, float>();
            _itemGo = new Dictionary<int, GameObject>();
            BuildingIDs = new List<int>();
            ResIDs = new List<int>();
        }

        public void Init()
        {
            // 加载建筑表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/GameBuilding");
            var itemDataList = CSVSerializer.Deserialize<GameBuildingData>(itemTableData.text);
            foreach (var itemData in itemDataList)
            {
                _gameBuildingDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                _itemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                _itemGo.Add(itemData.ItemID, itemGo);
            }

            BuildingIDs = _gameBuildingDataDict.Keys.ToList();
            BuildingIDs.Sort();
            // 归一化权重
            float totalWeight = 0;
            foreach (var itemId in BuildingIDs)
            {
                totalWeight += _gameBuildingDataDict[itemId].Weight;
                _itemWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in BuildingIDs)
            {
                _itemWeights[itemId] /= totalWeight;
            }

            // 加载资源道具表
            var resTableData = Resources.Load<TextAsset>("Data/GameResources");
            var resDataList = CSVSerializer.Deserialize<GameResData>(resTableData.text);
            foreach (var itemData in resDataList)
            {
                _gameResDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                _itemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                _itemGo.Add(itemData.ItemID, itemGo);
            }

            ResIDs = _gameResDataDict.Keys.ToList();
            ResIDs.Sort();
        }

        public GameBuildingData GetBuildingData(int itemId)
        {
            return GameBuildingDataDict[itemId];
        }

        public GameResData GetResData(int itemId)
        {
            return GameResDataDict[itemId];
        }

        public Sprite GetSprite(int itemID)
        {
            return _itemSpriteDict[itemID];
        }

        public GameObject GetItemGo(int itemID)
        {
            return _itemGo[itemID];
        }

        public int GetItemPrice(int selectItemId)
        {
            if (_gameResDataDict.TryGetValue(selectItemId, out var value1))
            {
                return value1.Price;
            }

            if (_gameBuildingDataDict.TryGetValue(selectItemId, out var value2))
            {
                return value2.Price;
            }

            return 0;
        }
    }
}