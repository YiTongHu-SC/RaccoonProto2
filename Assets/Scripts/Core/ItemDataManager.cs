using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Raccoon.Core
{
    public enum ItemType
    {
        Land,
        Building,
        Res
    }

    [Serializable]
    public struct LandData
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
    public struct BuildingData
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
    public struct ResData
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
        public Dictionary<int, LandData> LandDataDict { get; private set; } = new();
        public Dictionary<int, BuildingData> BuildingDataDict { get; set; } = new();
        public Dictionary<int, ResData> ResDataDict { get; private set; } = new();
        public Dictionary<int, Sprite> ItemSpriteDict { get; private set; } = new();
        public Dictionary<int, GameObject> ItemPrefab { get; private set; } = new();
        public Dictionary<int, float> BuildingWeights { get; private set; } = new();
        public Dictionary<int, float> ResWeights { get; private set; } = new();
        public Dictionary<int, float> LandWeights { get; private set; } = new();
        public List<int> LandIDs { get; private set; } = new();
        public List<int> BuildingIDs { get; private set; } = new();
        public List<int> ResIDs { get; private set; } = new();

        public void Init()
        {
            float totalWeight = 0;
            // 加载地块表
            var landTable = Resources.Load<TextAsset>("Data/GameLand");
            var landDataList = CSVSerializer.Deserialize<LandData>(landTable.text);
            foreach (var itemData in landDataList)
            {
                LandDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefab.Add(itemData.ItemID, itemGo);
            }

            LandIDs = LandDataDict.Keys.ToList();
            LandIDs.Sort();
            // 权重计算
            totalWeight = 0;
            foreach (var itemId in LandIDs)
            {
                totalWeight += LandDataDict[itemId].Weight;
                LandWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in LandIDs)
            {
                LandWeights[itemId] /= totalWeight;
            }

            // 加载建筑表
            // 加载建筑表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/GameBuilding");
            var itemDataList = CSVSerializer.Deserialize<BuildingData>(itemTableData.text);
            foreach (var itemData in itemDataList)
            {
                BuildingDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefab.Add(itemData.ItemID, itemGo);
            }

            BuildingIDs = BuildingDataDict.Keys.ToList();
            BuildingIDs.Sort();
            // 权重计算
            totalWeight = 0;
            foreach (var itemId in BuildingIDs)
            {
                totalWeight += BuildingDataDict[itemId].Weight;
                BuildingWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in BuildingIDs)
            {
                BuildingWeights[itemId] /= totalWeight;
            }

            // 加载资源表
            // 加载资源道具表
            var resTableData = Resources.Load<TextAsset>("Data/GameResources");
            var resDataList = CSVSerializer.Deserialize<ResData>(resTableData.text);
            foreach (var itemData in resDataList)
            {
                ResDataDict.Add(itemData.ItemID, itemData);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefab.Add(itemData.ItemID, itemGo);
            }

            ResIDs = ResDataDict.Keys.ToList();
            ResIDs.Sort();
            // 权重计算
            totalWeight = 0;
            foreach (var itemId in ResIDs)
            {
                totalWeight += ResDataDict[itemId].Weight;
                ResWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in ResIDs)
            {
                ResWeights[itemId] /= totalWeight;
            }
        }

        public BuildingData GetBuildingData(int itemId)
        {
            return BuildingDataDict[itemId];
        }

        public ResData GetResData(int itemId)
        {
            return ResDataDict[itemId];
        }

        public Sprite GetSprite(int itemID)
        {
            return ItemSpriteDict[itemID];
        }

        public GameObject GetItemPrefab(int itemID)
        {
            return ItemPrefab[itemID];
        }

        public int GetItemPrice(int selectItemId)
        {
            if (ResDataDict.TryGetValue(selectItemId, out var value1))
            {
                return value1.Price;
            }

            if (BuildingDataDict.TryGetValue(selectItemId, out var value2))
            {
                return value2.Price;
            }

            return 0;
        }

        public LandData GetLandData(int itemID)
        {
            return LandDataDict[itemID];
        }
    }
}