using Raccoon.Grid;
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
        private PlantStatus PlantState { get; set; }
        private float Progress { get; set; }
        public CropData CropData { get; private set; }
        private int Loop { get; set; }
        private int _addCoins;

        protected override void Awake()
        {
            base.Awake();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            Loop = 0;
            _addCoins = 0;
            SeedGo.SetActive(true);
            SetVisibility(false);
            SetWorkState(WorkState.Done);
            SetCropState(PlantStatus.Init);
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            CropData = GameData.Instance.ItemDataManager.CropDataDict[itemId];
            SeedVal = CropData.Grow1 * RaccoonMath.IntRate;
            GrowVal = CropData.Grow2 * RaccoonMath.IntRate;
            HarvestVal = CropData.Grow3 * RaccoonMath.IntRate;
            SetWorkLoad(CropData.Grow4);
        }

        public override void FixedTick(float deltaTime)
        {
            if (IsDead) return;
            base.FixedTick(deltaTime);
            float mul = 1.0f;
            foreach (var multiplier in CurrentCell.PlaceableData.GrowSpeedMultipliers)
            {
                mul *= multiplier;
            }

            switch (PlantState)
            {
                case PlantStatus.Init:
                    Progress += deltaTime * GrowSpeed * mul;
                    if (Progress > SeedVal)
                    {
                        SetCropState(PlantStatus.Grow);
                    }

                    break;
                case PlantStatus.Grow:
                    Progress += deltaTime * GrowSpeed * mul;
                    if (Progress > GrowVal)
                    {
                        SetCropState(PlantStatus.Ripe);
                    }

                    break;
                case PlantStatus.Ripe:
                    Progress += deltaTime * GrowSpeed * mul;
                    if (Progress > HarvestVal)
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
                    Progress = 0;
                    ResolverCrop.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    ResolverSeed.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    break;
                case PlantStatus.Grow:
                    Progress = 0;
                    SetVisibility(true);
                    SeedGo.SetActive(false);
                    ResolverCrop.SetCategoryAndLabel("Grow", ItemData.ItemID.ToString());
                    TriggerBounce();
                    break;
                case PlantStatus.Ripe:
                    Progress = 0;
                    ResolverCrop.SetCategoryAndLabel("Ripe", ItemData.ItemID.ToString());
                    TriggerBounce();
                    break;
                case PlantStatus.Harvest:
                    ResolverCrop.SetCategoryAndLabel("Harvest", ItemData.ItemID.ToString());
                    TriggerBounce();
                    ResetWork();
                    break;
            }
        }

        protected override void WorkDone()
        {
            if (IsDead) return;
            base.WorkDone();
            Debug.Log("OnWorkDone");
            SetCropState(PlantStatus.Ripe);
            // 获得食物价值的金币
            TakeFoodValue();
            GameData.Instance.GameUI.ShowAddCoins(_addCoins, this.transform.position);
            Loop += 1;
            if (Loop == CropData.LoopNum)
            {
                KillSelfDelay(0.3f);
            }
        }

        private void TakeFoodValue()
        {
            int num = CropData.FoodNum;
            foreach (var addon in CurrentCell.PlaceableData.FoodNumAddons)
            {
                num += addon;
            }

            int val = GameData.Instance.ItemDataManager.GetItemPrice(CropData.FoodItemID);
            foreach (var addon in CurrentCell.PlaceableData.PriceAddons)
            {
                val += addon;
            }

            float mul = 1.0f;
            foreach (var multiplier in CurrentCell.PlaceableData.PriceMultipliers)
            {
                mul *= multiplier;
            }

            _addCoins = Mathf.RoundToInt(num * val * mul);
            GameData.Instance.AddCoins(_addCoins);
            for (int i = 0; i < num; i++)
            {
                GameEvent.Instance.GetFoodEvent.RaiseEvent(CropData.CropItemID);
            }
        }

        protected override void OverrideWork(int val)
        {
            if (IsDead) return;
            TriggerBounce();
            base.OverrideWork(val);
        }

        public void Grow(int instanceClickWorkForce)
        {
            if (IsDead) return;
            TriggerBounce();
            Progress += instanceClickWorkForce;
        }
    }
}