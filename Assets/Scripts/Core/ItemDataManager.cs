using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum ItemQuality
    {
        Common,
        UnCommon,
        Rare
    }

    public enum ItemType
    {
        None,
        Building,
        Crop,
        Food,
        CardPack
    }

    [Serializable]
    public struct BuildingParameter
    {
        public int ItemID;
        public int Parameter0;
        public int Parameter1;
        public int Parameter2;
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
        public ItemQuality Quality;
        public ulong Value;
        public int Scope;
        public bool CanAddScope;
        public bool IsUnique;
    }

    [Serializable]
    public struct CropData
    {
        public int CropItemID;
        public int FoodItemID;
        public int LoopNum;
        public ulong FoodNum;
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
        public Dictionary<int, Sprite> ItemIconSpriteDict { get; private set; } = new();
        public Dictionary<int, GameObject> ItemPrefabs { get; private set; } = new();
        public Dictionary<int, GameObject> BuildingShowPrefabs { get; private set; } = new();
        public Dictionary<string, Sprite> CropSpriteDict { get; private set; } = new();
        public List<int> CardPackIDs { get; private set; } = new();
        public List<int> BuildingIDs { get; private set; } = new();
        public List<int> CommonBuildingIDs { get; private set; } = new();
        public List<int> UnCommonBuildingIDs { get; private set; } = new();
        public List<int> RareBuildingIDs { get; private set; } = new();
        public List<int> CropIDs { get; private set; } = new();
        public List<int> FoodIDs { get; private set; } = new();
        public Dictionary<int, int> BuildingIndex { get; set; } = new();
        public Dictionary<int, BuildingParameter> BuildingParameters { get; set; } = new();

        public void Init()
        {
            // 加载卡包数据
            var cardPackTable = Resources.Load<TextAsset>("Data/GameSheets/ItemData_CardPack");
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
                    Quality = readItemData.Quality,
                    Value = readItemData.Value,
                    Scope = 0,
                    IsUnique = false
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                CardPackIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemIconSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            // 加载建筑表
            // 加载建筑表,道具对应sprite
            var itemTableData = Resources.Load<TextAsset>("Data/GameSheets/ItemData_Building");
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
                    Quality = readItemData.Quality,
                    Value = readItemData.Value,
                    Scope = readItemData.Scope,
                    CanAddScope = readItemData.CanAddScope,
                    IsUnique = readItemData.IsUnique
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                BuildingIDs.Add(itemData.ItemID);
                switch (itemData.Quality)
                {
                    case ItemQuality.Common:
                        CommonBuildingIDs.Add(itemData.ItemID);
                        break;
                    case ItemQuality.UnCommon:
                        UnCommonBuildingIDs.Add(itemData.ItemID);
                        break;
                    case ItemQuality.Rare:
                        RareBuildingIDs.Add(itemData.ItemID);
                        break;
                }

                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemIconSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
                var buildingShow = Resources.Load<GameObject>(itemData.GameObjectPath + '_');
                BuildingShowPrefabs.Add(itemData.ItemID, buildingShow);
            }

            BuildingIDs.Sort();
            CommonBuildingIDs.Sort();
            UnCommonBuildingIDs.Sort();
            RareBuildingIDs.Sort();

            // 加载建筑参数
            var buildingParTableData = Resources.Load<TextAsset>("Data/GameSheets/BuildingParameters");
            var buildingParDataList = CSVSerializer.Deserialize<BuildingParameter>(buildingParTableData.text);
            foreach (var readItemData in buildingParDataList)
            {
                BuildingParameters.Add(readItemData.ItemID, readItemData);
            }

            // 加载作物表
            var resTableData = Resources.Load<TextAsset>("Data/GameSheets/ItemData_Crop");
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
                    Value = readItemData.Value,
                    Scope = 0,
                    IsUnique = false
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                CropIDs.Add(itemData.ItemID);
                var spIcon = Resources.Load<Sprite>(itemData.SpritePath);
                ItemIconSpriteDict.Add(itemData.ItemID, spIcon);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
                var spId = $"{readItemData.ItemID}";
                for (int i = 0; i < 4; i++)
                {
                    var spPath = $"{GameConfig.Instance.CropImagePath}/Crop_{spId}_{i}";
                    var sp = Resources.Load<Sprite>(spPath);
                    CropSpriteDict.Add($"{spId}_{i}", sp);
                }
            }

            CropIDs.Sort();

            // 加载食物表
            var foodTableData = Resources.Load<TextAsset>("Data/GameSheets/ItemData_Food");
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
                    Value = readItemData.Value
                };
                ItemDataDict.Add(itemData.ItemID, itemData);
                FoodIDs.Add(itemData.ItemID);
                var sp = Resources.Load<Sprite>(itemData.SpritePath);
                ItemIconSpriteDict.Add(itemData.ItemID, sp);
                var itemGo = Resources.Load<GameObject>(itemData.GameObjectPath);
                ItemPrefabs.Add(itemData.ItemID, itemGo);
            }

            FoodIDs.Sort();

            // 加载作物配置
            var cropTable = Resources.Load<TextAsset>("Data/GameSheets/CropFoodData");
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

        public Sprite GetIconSprite(int itemID)
        {
            return ItemIconSpriteDict[itemID];
        }

        private GameObject GetItemPrefab(int itemID)
        {
            return ItemPrefabs[itemID];
        }

        public GameObject GetBuildingShow(int itemID)
        {
            return BuildingShowPrefabs[itemID];
        }

        public ulong GetItemPrice(int selectItemId)
        {
            return ItemDataDict.TryGetValue(selectItemId, out var res) ? res.Value : 0;
        }

        public CardData GetCardData(int itemId)
        {
            return CardDataDict[itemId];
        }

        public BuildingParameter GetBuildingParameter(int itemID)
        {
            return BuildingParameters.TryGetValue(itemID, out var parameter) ? parameter : new BuildingParameter();
        }

        public void ReSortBuildings()
        {
            var buildings = BuildingIDs.ToList();
            BuildingIDs.Clear();
            foreach (var itemID in GameConfig.Instance.InitUnlock)
            {
                if (buildings.Contains(itemID))
                {
                    BuildingIDs.Add(itemID);
                }
            }

            foreach (var cardPack in GameData.Instance.TaskDataManager.AllCardPackTask)
            {
                foreach (var itemId in cardPack.UnLockCards)
                {
                    if (buildings.Contains(itemId))
                    {
                        BuildingIDs.Add(itemId);
                    }
                }
            }

            int index = 0;
            foreach (var itemId in BuildingIDs)
            {
                BuildingIndex.Add(itemId, index);
                index += 1;
            }
        }
    }
}