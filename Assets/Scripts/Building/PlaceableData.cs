using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlaceableData
    {
        // 金币提升百分比，求和叠加
        private Dictionary<Pawn, float> AnimalFoodPriceMultipliers { get; set; } = new();
        private Dictionary<Pawn, float> PriceMultipliers { get; set; } = new();
        private Dictionary<Pawn, long> PriceAddons { get; set; } = new();
        private Dictionary<Pawn, long> FoodNumAddons { get; set; } = new();
        private Dictionary<Pawn, float> GrowSpeedMultipliers { get; set; } = new();
        private Dictionary<Pawn, float> MoveSpeedUpMultipliers { get; set; } = new();
        private Dictionary<Pawn, float> HeroRecoveryMultipliers { get; set; } = new();
        private Dictionary<Pawn, float> WorkSpeedUpMultipliers { get; set; } = new();

        private Dictionary<Pawn, int> ScopeAddons { get; set; } = new();

        // 建筑Buff效果系数
        private Dictionary<Pawn, float> BuildingBuffMultipliers { get; set; } = new();

        public Dictionary<Pawn, float> BuildingSpecialParameters { get; private set; } = new();

        /// <summary>
        /// 已包含高塔buff
        /// </summary>
        public float TotalPriceMultiplier
        {
            get { return 1f + PriceMultipliers.Values.Sum() * TotalBuildingBuffMultiplier; }
        }

        /// <summary>
        /// 已包含高塔buff
        /// </summary>
        public float TotalAnimalFoodPriceMultiplier
        {
            get { return 1f + AnimalFoodPriceMultipliers.Values.Sum() * TotalBuildingBuffMultiplier; }
        }

        public long TotalPriceAddon
        {
            get { return Convert.ToInt64(PriceAddons.Values.Sum() * TotalBuildingBuffMultiplier); }
        }

        public long TotalFoodNumAddon
        {
            get { return Convert.ToInt64(FoodNumAddons.Values.Sum() * TotalBuildingBuffMultiplier); }
        }

        public float TotalGrowSpeedMultiplier
        {
            get { return 1f + (GrowSpeedMultipliers.Values.Sum() + RainGrowBuff) * TotalBuildingBuffMultiplier; }
        }

        public float TotalHeroRecoveryMultiplier
        {
            get { return 1f + HeroRecoveryMultipliers.Values.Sum() * TotalBuildingBuffMultiplier; }
        }

        public float TotalMoveSpeedUpMultiplier
        {
            get { return 1f + MoveSpeedUpMultipliers.Values.Sum() * TotalBuildingBuffMultiplier; }
        }

        public float TotalWorkSpeedUpMultiplier
        {
            get { return 1f + WorkSpeedUpMultipliers.Values.Sum() * TotalBuildingBuffMultiplier; }
        }

        public float TotalBuildingBuffMultiplier
        {
            get { return 1 + BuildingBuffMultipliers.Values.Sum(); }
        }

        public int TotalScope
        {
            get { return ScopeAddons.Values.Sum(); }
        }

        private float RainGrowBuff
        {
            get
            {
                return GameData.Instance.IsOnRain && GameData.Instance.IsActiveRainBuffCropGrowAbility
                    ? GameConfig.Instance.RainGrowBuff
                    : 0;
            }
        }

        public float RainDeBuff
        {
            get { return GameData.Instance.IsOnRain ? GameConfig.Instance.RainDeBuff : 1; }
        }

        public void AddHeroRecoveryMultipliers(Pawn owner, float val)
        {
            if (!HeroRecoveryMultipliers.TryAdd(owner, val))
            {
                HeroRecoveryMultipliers[owner] += val;
            }
        }

        public void RemoveHeroRecoveryMultipliers(Pawn owner)
        {
            HeroRecoveryMultipliers.Remove(owner);
        }

        public void AddMoveSpeedUpMultipliers(Pawn owner, float val)
        {
            if (!MoveSpeedUpMultipliers.TryAdd(owner, val))
            {
                MoveSpeedUpMultipliers[owner] += val;
            }
        }

        public void RemoveMoveSpeedUpMultipliers(Pawn owner)
        {
            MoveSpeedUpMultipliers.Remove(owner);
        }

        public void AddWorkSpeedUpMultipliers(Pawn owner, float val)
        {
            if (!WorkSpeedUpMultipliers.TryAdd(owner, val))
            {
                WorkSpeedUpMultipliers[owner] += val;
            }
        }

        public void RemoveWorkSpeedUpMultipliers(Pawn owner)
        {
            WorkSpeedUpMultipliers.Remove(owner);
        }

        public void AddGrowSpeedMultipliers(Pawn owner, float val)
        {
            if (!GrowSpeedMultipliers.TryAdd(owner, val))
            {
                GrowSpeedMultipliers[owner] += val;
            }
        }

        public void RemoveGrowSpeedMultipliers(Pawn owner)
        {
            GrowSpeedMultipliers.Remove(owner);
        }

        public void AddAnimalFoodPriceMultiplier(Pawn owner, float val)
        {
            if (!AnimalFoodPriceMultipliers.TryAdd(owner, val))
            {
                AnimalFoodPriceMultipliers[owner] += val;
            }
        }

        public void RemoveAnimalFoodPriceMultiplier(Pawn owner)
        {
            AnimalFoodPriceMultipliers.Remove(owner);
        }

        public void AddPriceMultiplier(Pawn owner, float val)
        {
            if (!PriceMultipliers.TryAdd(owner, val))
            {
                PriceMultipliers[owner] += val;
            }
        }

        public void RemovePriceMultiplier(Pawn owner)
        {
            PriceMultipliers.Remove(owner);
        }

        public void AddPriceAddon(Pawn owner, long addon)
        {
            if (!PriceAddons.TryAdd(owner, addon))
            {
                PriceAddons[owner] += addon;
            }
        }

        public void RemovePriceAddon(Pawn owner)
        {
            PriceAddons.Remove(owner);
        }

        public void AddFoodNumAddon(Pawn owner, long addon)
        {
            if (!FoodNumAddons.TryAdd(owner, addon))
            {
                FoodNumAddons[owner] += addon;
            }
        }

        public void RemoveFoodNumAddon(Pawn owner)
        {
            FoodNumAddons.Remove(owner);
        }

        public void AddBuildingBuffMultiplier(Pawn owner, float multiplier)
        {
            if (!BuildingBuffMultipliers.TryAdd(owner, multiplier))
            {
                BuildingBuffMultipliers[owner] += multiplier;
            }
        }

        public void RemoveBuildingBuffMultiplier(Pawn owner)
        {
            BuildingBuffMultipliers.Remove(owner);
        }

        public void AddScope(Pawn owner, int addon)
        {
            if (!ScopeAddons.TryAdd(owner, addon))
            {
                ScopeAddons[owner] += addon;
            }
        }

        public void RemoveScopeAddon(Pawn owner)
        {
            ScopeAddons.Remove(owner);
        }

        public void AddBuildingSpecialParameter(Pawn owner, float parameter)
        {
            if (!BuildingSpecialParameters.TryAdd(owner, parameter))
            {
                BuildingSpecialParameters[owner] += parameter;
            }
        }

        public void RemoveBuildingSpecialParameter(Pawn owner)
        {
            BuildingSpecialParameters.Remove(owner);
        }
    }
}