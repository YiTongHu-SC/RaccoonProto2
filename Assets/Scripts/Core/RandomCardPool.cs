using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class RandomCardPool
    {
        public CardPoolData CardPoolData;
        private float LandWeight { get; set; }
        private float CommonWeight { get; set; }
        private float UnitCommonWeight { get; set; }
        private float UnCommonWeight { get; set; }
        private float UnitUnCommonWeight { get; set; }
        private float RareWeight { get; set; }
        private float UnitRareWeight { get; set; }
        private List<int> _buildings = new();
        public Dictionary<int, float> BuildingWeights { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsCommon { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsUnCommon { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsRare { get; private set; } = new();
        private int BuildingCommonCount { get; set; }
        private int BuildingUnCommonCount { get; set; }
        private int BuildingRareCommonCount { get; set; }

        public RandomCardPool(CardPoolData data)
        {
            CardPoolData = data;
        }

        public void Init()
        {
            LandWeight = CardPoolData.CValLand;
            CommonWeight = CardPoolData.CValCommon;
            UnCommonWeight = CardPoolData.CValUnCommon;
            RareWeight = CardPoolData.CValRare;

            // 归一化品质权重
            var totalQualityWeight = CommonWeight + UnCommonWeight + RareWeight;
            UnitCommonWeight = CommonWeight / totalQualityWeight;
            UnitUnCommonWeight = UnCommonWeight / totalQualityWeight;
            UnitRareWeight = RareWeight / totalQualityWeight;
            RefreshBuildings();
        }

        private void RefreshBuildingWeights()
        {
            // 归一化建筑权重
            var totalWeight = 0f;
            totalWeight = BuildingWeights.Keys.Sum(
                itemId => GameData.Instance.ItemDataManager.GetItemData(itemId).Quality == ItemQuality.Common
                    ? BuildingWeights[itemId]
                    : 0);
            var commonBuildings = UnitBuildingWeightsCommon.Keys.ToList();
            foreach (var itemId in commonBuildings)
            {
                UnitBuildingWeightsCommon[itemId] = BuildingWeights[itemId] / totalWeight;
            }

            totalWeight = BuildingWeights.Keys.Sum(
                itemId => GameData.Instance.ItemDataManager.GetItemData(itemId).Quality == ItemQuality.UnCommon
                    ? BuildingWeights[itemId]
                    : 0);
            var uncommonBuildings = UnitBuildingWeightsUnCommon.Keys.ToList();
            foreach (var itemId in uncommonBuildings)
            {
                UnitBuildingWeightsUnCommon[itemId] = BuildingWeights[itemId] / totalWeight;
            }

            totalWeight = BuildingWeights.Keys.Sum(
                itemId => GameData.Instance.ItemDataManager.GetItemData(itemId).Quality == ItemQuality.Rare
                    ? BuildingWeights[itemId]
                    : 0);
            var rareBuildings = UnitBuildingWeightsRare.Keys.ToList();
            foreach (var itemId in rareBuildings)
            {
                UnitBuildingWeightsRare[itemId] = BuildingWeights[itemId] / totalWeight;
            }
        }

        public int GetRandomCard()
        {
            RefreshBuildingWeights();
            // cardType = ItemType.None;
            // 随机地块
            var rndLand = Random.value;
            if (rndLand < LandWeight)
            {
                LandWeight = CardPoolData.CValLand; // PRD-Algorithm
                // cardType = ItemType.Land;
                return GameConfig.Instance.LandID;
            }
            else
            {
                LandWeight += CardPoolData.CValLand; // PRD-Algorithm
                // cardType = ItemType.Building;
                // 随机建筑品质
                var rndQuality = Random.value;
                if (rndQuality < UnitRareWeight && BuildingRareCommonCount > 0)
                {
                    // 罕见品质 // PRD-Algorithm
                    CommonWeight += CardPoolData.CValCommon;
                    UnCommonWeight += CardPoolData.CValUnCommon;
                    RareWeight = CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.Rare);
                    UpdateWeights(building, ItemQuality.Rare);
                    return building;
                }
                else if (rndQuality < UnitCommonWeight + UnitRareWeight && BuildingUnCommonCount > 0)
                {
                    // 稀有品质 // PRD-Algorithm
                    CommonWeight += CardPoolData.CValCommon;
                    UnCommonWeight = CardPoolData.CValUnCommon;
                    RareWeight += CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.UnCommon);
                    UpdateWeights(building, ItemQuality.UnCommon);
                    return building;
                }
                else if (BuildingCommonCount > 0)
                {
                    // 普通品质 // PRD-Algorithm
                    CommonWeight = CardPoolData.CValCommon;
                    UnCommonWeight += CardPoolData.CValUnCommon;
                    RareWeight += CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.Common);
                    UpdateWeights(building, ItemQuality.Common);
                    return building;
                }
            }

            return GameConfig.Instance.LandID;
        }

        private int GetRandomBuilding(ItemQuality quality)
        {
            var rndBuilding = Random.value;
            var val = 0f;
            switch (quality)
            {
                case ItemQuality.Common:
                    foreach (var buildingId in UnitBuildingWeightsCommon.Keys)
                    {
                        val += UnitBuildingWeightsCommon[buildingId];
                        if (rndBuilding < val)
                        {
                            return buildingId;
                        }
                    }

                    break;
                case ItemQuality.UnCommon:
                    foreach (var buildingId in UnitBuildingWeightsUnCommon.Keys)
                    {
                        val += UnitBuildingWeightsUnCommon[buildingId];
                        if (rndBuilding < val)
                        {
                            return buildingId;
                        }
                    }

                    break;
                case ItemQuality.Rare:
                    foreach (var buildingId in UnitBuildingWeightsRare.Keys)
                    {
                        val += UnitBuildingWeightsRare[buildingId];
                        if (rndBuilding < val)
                        {
                            return buildingId;
                        }
                    }

                    break;
            }

            return _buildings[0];
        }

        private void UpdateWeights(int updateId, ItemQuality quality)
        {
            var val = 0f;
            switch (quality)
            {
                case ItemQuality.Common:
                    val = 1f / BuildingCommonCount;
                    break;
                case ItemQuality.UnCommon:
                    val = 1f / BuildingUnCommonCount;
                    break;
                case ItemQuality.Rare:
                    val = 1f / BuildingRareCommonCount;
                    break;
            }

            foreach (var buildingId in _buildings.Where(
                         buildingId => buildingId != updateId &&
                                       GameData.Instance.ItemDataManager.GetItemData(buildingId).Quality == quality))
            {
                BuildingWeights[buildingId] += val;
            }

            BuildingWeights[updateId] = val;
        }

        public void RefreshBuildings()
        {
            _buildings.Clear();
            foreach (var building in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                if (GameData.Instance.GameProcessManager.ItemStatusData[building].UnlockStatus ==
                    ItemUnlockStatus.Unlocked)
                {
                    _buildings.Add(building);
                }
            }

            BuildingCommonCount = 0;
            BuildingUnCommonCount = 0;
            BuildingRareCommonCount = 0;
            foreach (var itemId in _buildings)
            {
                switch (GameData.Instance.ItemDataManager.GetItemData(itemId).Quality)
                {
                    case ItemQuality.Common:
                        BuildingCommonCount++;
                        break;
                    case ItemQuality.UnCommon:
                        BuildingUnCommonCount++;
                        break;
                    case ItemQuality.Rare:
                        BuildingRareCommonCount++;
                        break;
                }
            }

            BuildingWeights.Clear();
            UnitBuildingWeightsCommon.Clear();
            UnitBuildingWeightsUnCommon.Clear();
            UnitBuildingWeightsRare.Clear();
            foreach (var itemId in _buildings)
            {
                float val = 0f;
                switch (GameData.Instance.ItemDataManager.GetItemData(itemId).Quality)
                {
                    case ItemQuality.Common:
                        val = 1f / BuildingCommonCount;
                        BuildingWeights.Add(itemId, val);
                        UnitBuildingWeightsCommon.Add(itemId, val);
                        break;
                    case ItemQuality.UnCommon:
                        val = 1f / BuildingUnCommonCount;
                        BuildingWeights.Add(itemId, val);
                        UnitBuildingWeightsUnCommon.Add(itemId, val);
                        break;
                    case ItemQuality.Rare:
                        val = 1f / BuildingRareCommonCount;
                        BuildingWeights.Add(itemId, val);
                        UnitBuildingWeightsRare.Add(itemId, val);
                        break;
                }
            }
        }
    }
}