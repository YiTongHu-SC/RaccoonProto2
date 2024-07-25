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
        private List<int> Buildings => GameData.Instance.ItemDataManager.BuildingIDs;
        public Dictionary<int, float> BuildingWeights { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsCommon { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsUnCommon { get; private set; } = new();
        public Dictionary<int, float> UnitBuildingWeightsRare { get; private set; } = new();
        private float CValBuildingCommon { get; set; }
        private float CValBuildingUnCommon { get; set; }
        private float CValBuildingRareCommon { get; set; }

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

            CValBuildingCommon = GameData.Instance.ItemDataManager.CommonBuildingIDs.Count;
            CValBuildingUnCommon = GameData.Instance.ItemDataManager.UnCommonBuildingIDs.Count;
            CValBuildingRareCommon = GameData.Instance.ItemDataManager.RareBuildingIDs.Count;
            // Building Weights
            foreach (var itemId in Buildings)
            {
                var cval = 0f;
                switch (GameData.Instance.ItemDataManager.GetItemData(itemId).Quality)
                {
                    case ItemQuality.Common:
                        cval = 1f / CValBuildingCommon;
                        BuildingWeights.Add(itemId, cval);
                        UnitBuildingWeightsCommon.Add(itemId, cval);
                        break;
                    case ItemQuality.UnCommon:
                        cval = 1f / CValBuildingUnCommon;
                        BuildingWeights.Add(itemId, cval);
                        UnitBuildingWeightsUnCommon.Add(itemId, cval);
                        break;
                    case ItemQuality.Rare:
                        cval = 1f / CValBuildingRareCommon;
                        BuildingWeights.Add(itemId, cval);
                        UnitBuildingWeightsRare.Add(itemId, cval);
                        break;
                }
            }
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

            // 归一化品质权重
            var totalQualityWeight = CommonWeight + UnCommonWeight + RareWeight;
            UnitCommonWeight = CommonWeight / totalQualityWeight;
            UnitUnCommonWeight = UnCommonWeight / totalQualityWeight;
            UnitRareWeight = RareWeight / totalQualityWeight;
        }

        public int GetRandomCard(out ItemType cardType)
        {
            RefreshBuildingWeights();
            cardType = ItemType.None;
            // 随机地块
            var rndLand = Random.value;
            if (rndLand < LandWeight)
            {
                LandWeight = CardPoolData.CValLand; // PRD-Algorithm
                cardType = ItemType.Land;
                return GameData.Instance.ItemDataManager.LandIDs[0];
            }
            else
            {
                LandWeight += CardPoolData.CValLand; // PRD-Algorithm
                cardType = ItemType.Building;
                // TODO: 随机建筑品质
                var rndQuality = Random.value;
                if (rndQuality < UnitCommonWeight)
                {
                    // 普通品质 // PRD-Algorithm
                    CommonWeight = CardPoolData.CValCommon;
                    UnCommonWeight += CardPoolData.CValUnCommon;
                    RareWeight += CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.Common);
                    UpdateWeights(building, ItemQuality.Common);
                    return building;
                }
                else if (rndQuality < UnitUnCommonWeight + UnitCommonWeight)
                {
                    // 稀有品质 // PRD-Algorithm
                    CommonWeight += CardPoolData.CValCommon;
                    UnCommonWeight = CardPoolData.CValUnCommon;
                    RareWeight += CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.UnCommon);
                    UpdateWeights(building, ItemQuality.UnCommon);
                    return building;
                }
                else
                {
                    // 罕见品质 // PRD-Algorithm
                    CommonWeight += CardPoolData.CValCommon;
                    UnCommonWeight += CardPoolData.CValUnCommon;
                    RareWeight = CardPoolData.CValRare;
                    int building = GetRandomBuilding(ItemQuality.Rare);
                    UpdateWeights(building, ItemQuality.Rare);
                    return building;
                }
            }

            return 0;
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

            return Buildings[0];
        }

        private void UpdateWeights(int updateId, ItemQuality quality)
        {
            var val = 0f;
            switch (quality)
            {
                case ItemQuality.Common:
                    val = 1 / CValBuildingCommon;
                    break;
                case ItemQuality.UnCommon:
                    val = 1 / CValBuildingUnCommon;
                    break;
                case ItemQuality.Rare:
                    val = 1 / CValBuildingRareCommon;
                    break;
            }

            foreach (var buildingId in Buildings.Where(
                         buildingId => buildingId != updateId &&
                                       GameData.Instance.ItemDataManager.GetItemData(buildingId).Quality == quality))
            {
                BuildingWeights[buildingId] += val;
            }

            BuildingWeights[updateId] = val;
        }
    }
}