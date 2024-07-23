using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public enum ItemType
    {
        None,
        Land,
        Building,
        Crop,
        Food,
        CardPack
    }

    [Serializable]
    public struct ItemData
    {
        public int ItemID;
        public ItemType ItemType;
        public string Name;
        public string SpritePath;
        public string GameObjectPath;
        public string Description;
        public float Weight;
        public int Value;
    }

    [Serializable]
    public struct CropData
    {
        public int CropItemID;
        public int FoodItemID;
        public int LoopNum;
        public int FoodNum;
        public int Grow1;
        public int Grow2;
        public int Grow3;
        public int Grow4;
    }

    public class CardData
    {
        public ItemData ItemData;
        public GameObject PlaceablePrefab;
        public int ItemID => ItemData.ItemID;
        public ItemType ItemType => ItemData.ItemType;
    }

    public class ItemDataManager
    {
        public Dictionary<int, ItemData> ItemDataDict { get; private set; } = new();
        public Dictionary<int, CardData> CardDataDict { get; private set; } = new();
        public Dictionary<int, CropData> CropDataDict { get; private set; } = new();
        public Dictionary<int, Sprite> ItemSpriteDict { get; private set; } = new();
        public Dictionary<int, GameObject> ItemPrefabs { get; private set; } = new();
        public Dictionary<int, GameObject> BuildingShowPrefabs { get; private set; } = new();
        public Dictionary<int, float> BuildingWeights { get; private set; } = new();
        public Dictionary<int, float> ResWeights { get; private set; } = new();
        public Dictionary<int, float> LandWeights { get; private set; } = new();
        public List<int> CardPackIDs { get; private set; } = new();
        public List<int> LandIDs { get; private set; } = new();
        public List<int> BuildingIDs { get; private set; } = new();
        public List<int> CropIDs { get; private set; } = new();
        public List<int> FoodIDs { get; private set; } = new();

        public void Init()
        {
            float totalWeight = 0;
            // 加载卡包数据
            var cardPackTable = Resources.Load<TextAsset>("Data/ItemData_CardPack");
            var cardPackDataList = CSVSerializer.Deserialize<ItemData>(cardPackTable.text);
            foreach (var readItemData in cardPackDataList)
            {
                var itemData = new ItemData()
                {
                    ItemID = readItemData.ItemID,
                    ItemType = ItemType.CardPack,
                    Name = readItemData.Name,
                    SpritePath = readItemData.SpritePath,
                    GameObjectPath = readItemData.GameObjectPath,
                    Description = readItemData.Description,
                    Weight = readItemData.Weight,
                    Value = readItemData.Value
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                CardPackIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            // 加载地块表
            var landTable = Resources.Load<TextAsset>("Data/ItemData_Land");
            var landDataList = CSVSerializer.Deserialize<ItemData>(landTable.text);
            foreach (var readItemData in landDataList)
            {
                var itemData = new ItemData()
                {
                    ItemID = readItemData.ItemID,
                    ItemType = ItemType.Land,
                    Name = readItemData.Name,
                    SpritePath = readItemData.SpritePath,
                    GameObjectPath = readItemData.GameObjectPath,
                    Description = readItemData.Description,
                    Weight = readItemData.Weight,
                    Value = readItemData.Value
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                LandIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            LandIDs.Sort();

            // 权重计算
            totalWeight = 0;
            foreach (var itemId in LandIDs)
            {
                totalWeight += ItemDataDict[itemId].Weight;
                LandWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in LandIDs)
            {
                LandWeights[itemId] /= totalWeight;
            }

            // 加载建筑表
            // 加载建筑表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/ItemData_Building");
            var itemDataList = CSVSerializer.Deserialize<ItemData>(itemTableData.text);
            foreach (var readItemData in itemDataList)
            {
                var itemData = new ItemData()
                {
                    ItemID = readItemData.ItemID,
                    ItemType = ItemType.Building,
                    Name = readItemData.Name,
                    SpritePath = readItemData.SpritePath,
                    GameObjectPath = readItemData.GameObjectPath,
                    Description = readItemData.Description,
                    Weight = readItemData.Weight,
                    Value = readItemData.Value
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                BuildingIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
                var buildingShow = Resources.Load<GameObject>(itemData.GameObjectPath + '_');
                BuildingShowPrefabs.Add(itemData.ItemID, buildingShow);
            }

            BuildingIDs.Sort();
            // 权重计算
            totalWeight = 0;
            foreach (var itemId in BuildingIDs)
            {
                totalWeight += ItemDataDict[itemId].Weight;
                BuildingWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in BuildingIDs)
            {
                BuildingWeights[itemId] /= totalWeight;
            }

            // 加载作物表
            // 加载作物表
            var resTableData = Resources.Load<TextAsset>("Data/ItemData_Crop");
            var resDataList = CSVSerializer.Deserialize<ItemData>(resTableData.text);
            foreach (var readItemData in resDataList)
            {
                var itemData = new ItemData()
                {
                    ItemID = readItemData.ItemID,
                    ItemType = ItemType.Crop,
                    Name = readItemData.Name,
                    SpritePath = readItemData.SpritePath,
                    GameObjectPath = readItemData.GameObjectPath,
                    Description = readItemData.Description,
                    Weight = readItemData.Weight,
                    Value = readItemData.Value
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                CropIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            CropIDs.Sort();
            // 权重计算
            totalWeight = 0;
            foreach (var itemId in CropIDs)
            {
                totalWeight += ItemDataDict[itemId].Weight;
                ResWeights.Add(itemId, totalWeight);
            }

            foreach (var itemId in CropIDs)
            {
                ResWeights[itemId] /= totalWeight;
            }

            // 加载食物表
            var foodTableData = Resources.Load<TextAsset>("Data/ItemData_Food");
            var foodDataList = CSVSerializer.Deserialize<ItemData>(foodTableData.text);
            foreach (var readItemData in foodDataList)
            {
                var itemData = new ItemData()
                {
                    ItemID = readItemData.ItemID,
                    ItemType = ItemType.Food,
                    Name = readItemData.Name,
                    SpritePath = readItemData.SpritePath,
                    GameObjectPath = readItemData.GameObjectPath,
                    Description = readItemData.Description,
                    Weight = readItemData.Weight,
                    Value = readItemData.Value,
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                FoodIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            FoodIDs.Sort();

            // 加载作物配置
            var cropTable = Resources.Load<TextAsset>("Data/CropFoodData");
            var cropDataList = CSVSerializer.Deserialize<CropData>(cropTable.text);
            foreach (var cropData in cropDataList)
            {
                CropDataDict.Add(cropData.CropItemID, cropData);
            }

            // 卡牌数据
            foreach (var itemId in ItemDataDict.Keys)
            {
                CardDataDict.Add(itemId, new CardData()
                {
                    ItemData = ItemDataDict[itemId],
                    PlaceablePrefab = GetItemPrefab(itemId),
                });
            }
        }

        public ItemData GetItemData(int itemid)
        {
            return ItemDataDict[itemid];
        }

        public Sprite GetSprite(int itemID)
        {
            return ItemSpriteDict[itemID];
        }

        public GameObject GetItemPrefab(int itemID)
        {
            return ItemPrefabs[itemID];
        }

        public GameObject GetBuildingShow(int itemID)
        {
            return BuildingShowPrefabs[itemID];
        }

        public int GetItemPrice(int selectItemId)
        {
            return ItemDataDict.TryGetValue(selectItemId, out var res) ? res.Value : 0;
        }

        public CardData GetCardData(int itemId)
        {
            return CardDataDict[itemId];
        }

        public int GetRandomBuilding()
        {
            float rnd = Random.value;
            foreach (var weight in BuildingWeights)
            {
                if (weight.Value > rnd)
                {
                    return weight.Key;
                }
            }

            return BuildingIDs[0];
        }
    }
}