using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PlantStatus
    {
        Init,
        Grow,
        Ripe,
        Harvest
    }

    public class Crop : Placeable
    {
        [SerializeField] private SpriteRenderer MainImage;
        [SerializeField] private SpriteRenderer SeedImage;
        public int GrowSpeed;
        private int SeedVal { get; set; }
        private int GrowVal { get; set; }
        private int HarvestVal { get; set; }
        public PlantStatus PlantState { get; private set; }
        private CropData CropData { get; set; }
        private int Loop { get; set; }
        public long FoodNum { get; private set; }
        public long AddCoins { get; private set; }

        public override void OnSpawn()
        {
            base.OnSpawn();
            Loop = 0;
            AddCoins = 0;
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            CropData = GameData.Instance.ItemDataManager.CropDataDict[itemId];
            SeedVal = CropData.Grow1 * RaccoonMath.IntRate;
            GrowVal = SeedVal + CropData.Grow2 * RaccoonMath.IntRate;
            HarvestVal = GrowVal + CropData.Grow3 * RaccoonMath.IntRate;
            SetWorkLoad(CropData.Grow1 + CropData.Grow2 + CropData.Grow3 + CropData.Grow4);
            SetCropState(PlantStatus.Init);
        }

        public override void FixedTick(float deltaTime)
        {
            if (IsDead) return;
            base.FixedTick(deltaTime);
            float mul = CurrentCell.PlaceableData.TotalGrowSpeedMultiplier;
            switch (PlantState)
            {
                case PlantStatus.Init:
                    CurrentProgress += (int)(deltaTime * GrowSpeed * mul);
                    if (CurrentProgress > SeedVal)
                    {
                        SetCropState(PlantStatus.Grow);
                    }

                    break;
                case PlantStatus.Grow:
                    CurrentProgress += (int)(deltaTime * GrowSpeed * mul);
                    if (CurrentProgress > GrowVal)
                    {
                        SetCropState(PlantStatus.Ripe);
                    }

                    break;
                case PlantStatus.Ripe:
                    CurrentProgress += (int)(deltaTime * GrowSpeed * mul);
                    if (CurrentProgress > HarvestVal)
                    {
                        SetCropState(PlantStatus.Harvest);
                    }

                    break;
            }
        }

        private void SetCropState(PlantStatus status)
        {
            PlantState = status;
            switch (status)
            {
                case PlantStatus.Init:
                    MainImage.sprite = GameData.Instance.ItemDataManager.CropSpriteDict[$"{ItemID}_{0}"];
                    SeedImage.sprite = GameData.Instance.ItemDataManager.CropSpriteDict[$"{ItemID}_{0}"];
                    SetVisibility(false);
                    SeedImage.gameObject.SetActive(true);
                    break;
                case PlantStatus.Grow:
                    SetVisibility(true);
                    SeedImage.gameObject.SetActive(false);
                    MainImage.sprite = GameData.Instance.ItemDataManager.CropSpriteDict[$"{ItemID}_{1}"];
                    TriggerBounce();
                    break;
                case PlantStatus.Ripe:
                    SetVisibility(true);
                    SeedImage.gameObject.SetActive(false);
                    CurrentProgress = GrowVal;
                    MainImage.sprite = GameData.Instance.ItemDataManager.CropSpriteDict[$"{ItemID}_{2}"];
                    TriggerBounce();
                    SetWorkState(WorkState.Idle);
                    break;
                case PlantStatus.Harvest:
                    SetVisibility(true);
                    SeedImage.gameObject.SetActive(false);
                    MainImage.sprite = GameData.Instance.ItemDataManager.CropSpriteDict[$"{ItemID}_{3}"];
                    TriggerBounce();
                    break;
            }
        }

        public void TakeFoodOnly()
        {
            base.WorkDone();
            if (IsDead) return;
            SetCropState(PlantStatus.Ripe);
            FoodNum = GetFoodNum();
            AddCoins = GetFoodValue();
            if (CurrentWorker)
            {
                CurrentWorker.OnGotFood?.Invoke(FoodNum);
                CurrentWorker.OnGotCoins?.Invoke(AddCoins);
            }

            GameData.Instance.GameUI.ShowAddCropsDelay(ItemID, FoodNum, transform.position,
                GameConfig.Instance.ShowAddDelayFirst);
            GameEvent.Instance.GetFoodEvent.RaiseEvent(CropData.CropItemID, FoodNum);
            Loop += 1;
            if (Loop == CropData.LoopNum)
            {
                KillSelfDelay(RaccoonMath.DespawnDelay);
            }
        }

        private long GetFoodNum()
        {
            var foodNum = CropData.FoodNum;
            foodNum += CurrentCell.PlaceableData.TotalFoodNumAddon;
            return foodNum;
        }

        protected override void WorkDone()
        {
            if (IsDead) return;
            TakeFoodOnly();
            GameData.Instance.AddCoins(AddCoins);
            GameData.Instance.GameUI.ShowAddCoinsDelay(AddCoins, this.transform.position,
                GameConfig.Instance.ShowAddDelaySecond);
        }

        public long GetFoodValue()
        {
            var val = GameData.Instance.ItemDataManager.GetItemPrice(CropData.FoodItemID);
            val += CurrentCell.PlaceableData.TotalPriceAddon;
            var mul = CurrentCell.PlaceableData.TotalPriceMultiplier;
            return Convert.ToInt64(mul * FoodNum * val);
        }

        protected override void OverrideWork(int val)
        {
            if (IsDead) return;
            TriggerBounce();
            if (PlantState != PlantStatus.Harvest)
            {
                if (CurrentProgress + val > HarvestVal)
                {
                    val = HarvestVal - CurrentProgress;
                }
            }

            base.OverrideWork(val);
        }

        /// <summary>
        /// 生长
        /// </summary>
        /// <param name="instanceClickWorkForce"></param>
        public void Grow(int instanceClickWorkForce)
        {
            if (IsDead) return;
            TriggerBounce();
            CurrentProgress += instanceClickWorkForce;
            CurrentProgress = Mathf.Clamp(CurrentProgress, 0, RealWorkLoad);
        }

        public void SetWorkDone()
        {
            WorkDone();
        }

        public void KillByEnemy()
        {
            KillSelfDelay(RaccoonMath.DespawnDelay);
        }

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add($"{PlantState}");
        }

        public override void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            base.CopyFromSavingData(output, workState, progress);
            if (Enum.TryParse(output[0], out PlantStatus plantStatus))
            {
                SetCropState(plantStatus);
            }
        }

        public void DoWorkPercent()
        {
            if (WorkState == WorkState.Done)
            {
                return;
            }

            var val = (int)(RealWorkLoad * CropData.ClickPercent);
            OverrideWork(val);
        }
    }
}