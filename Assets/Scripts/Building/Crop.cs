using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.U2D.Animation;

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
        [SerializeField] private GameObject SeedGo;
        [SerializeField] private SpriteResolver ResolverSeed;
        [SerializeField] private SpriteResolver ResolverCrop;
        public int GrowSpeed;
        public int SeedVal { get; private set; }
        public int GrowVal { get; private set; }
        public int HarvestVal { get; private set; }

        public PlantStatus PlantState { get; set; }

        // private float Progress { get; set; }
        public CropData CropData { get; private set; }
        private int Loop { get; set; }
        private int _addCoins;
        public int FoodNum { get; private set; }

        public override void OnSpawn()
        {
            base.OnSpawn();
            Loop = 0;
            _addCoins = 0;
            SeedGo.SetActive(true);
            SetVisibility(false);
            // SetWorkState(WorkState.Done);
            // SetCropState(PlantStatus.Init);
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
                    ResolverCrop.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    ResolverSeed.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    break;
                case PlantStatus.Grow:
                    SetVisibility(true);
                    SeedGo.SetActive(false);
                    ResolverCrop.SetCategoryAndLabel("Grow", ItemData.ItemID.ToString());
                    TriggerBounce();
                    break;
                case PlantStatus.Ripe:
                    CurrentProgress = GrowVal;
                    ResolverCrop.SetCategoryAndLabel("Ripe", ItemData.ItemID.ToString());
                    TriggerBounce();
                    SetWorkState(WorkState.Idle);
                    break;
                case PlantStatus.Harvest:
                    ResolverCrop.SetCategoryAndLabel("Harvest", ItemData.ItemID.ToString());
                    TriggerBounce();
                    // ResetWork();
                    break;
            }
        }

        public void TakeFoodOnly()
        {
            base.WorkDone();
            if (IsDead) return;
            SetCropState(PlantStatus.Ripe);
            _addCoins = GetFoodValue();
            GameData.Instance.GameUI.ShowAddCrops(ItemID, FoodNum, transform.position);
            for (int i = 0; i < FoodNum; i++)
            {
                GameEvent.Instance.GetFoodEvent.RaiseEvent(CropData.CropItemID);
            }

            Loop += 1;
            if (Loop == CropData.LoopNum)
            {
                KillSelfDelay(RaccoonMath.DespawnDelay);
            }
        }

        protected override void WorkDone()
        {
            if (IsDead) return;
            TakeFoodOnly();
            GameData.Instance.AddCoins(_addCoins);
            GameData.Instance.GameUI.ShowAddCoins(_addCoins, this.transform.position, delay: 0.2f);
        }

        public int GetFoodValue()
        {
            FoodNum = CropData.FoodNum;
            FoodNum += CurrentCell.PlaceableData.TotalFoodNumAddon;

            int val = GameData.Instance.ItemDataManager.GetItemPrice(CropData.FoodItemID);
            val += CurrentCell.PlaceableData.TotalPriceAddon;

            float mul = CurrentCell.PlaceableData.TotalPriceMultiplier;

            return Mathf.RoundToInt(FoodNum * val * mul);
        }

        protected override void OverrideWork(int val)
        {
            if (IsDead) return;
            TriggerBounce();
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
            // TDOO: despawn
            KillSelfDelay(RaccoonMath.DespawnDelay);
        }
    }
}