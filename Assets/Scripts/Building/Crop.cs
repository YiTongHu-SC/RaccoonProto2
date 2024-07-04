using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PlantStatus
    {
        Idle,
        Grow,
        Mature,
        Harvest
    }

    public class Crop : Placeable
    {
        public float GrowSpeed;
        public float SeedVal;
        public float GrowVal;
        public float HarvestVal;

        private PlantStatus PlantState { get; set; }
        private float Progress { get; set; }
        private Animator _animator;
        private static readonly int Grow = Animator.StringToHash("Grow");
        private static readonly int StartGrow = Animator.StringToHash("StartGrow");
        private static readonly int StartHarvest = Animator.StringToHash("StartHarvest");
        private static readonly int EndHarvest = Animator.StringToHash("EndHarvest");
        public CropData CropData { get; private set; }
        private int Loop { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetWorkState(WorkState.Done);
            _animator.SetFloat(Grow, 0);
            Loop = 0;
            Progress = 0;
            PlantState = PlantStatus.Idle;
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            CropData = GameData.Instance.ItemDataManager.CropDataDict[itemId];
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            float mul = 1.0f;
            foreach (var multiplier in CurrentCell.PlaceableData.GrowSpeedMultipliers)
            {
                mul *= multiplier;
            }

            switch (PlantState)
            {
                case PlantStatus.Idle:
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
                        SetCropState(PlantStatus.Mature);
                    }

                    break;
                case PlantStatus.Mature:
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
                case PlantStatus.Idle:
                    Progress = 0;
                    break;
                case PlantStatus.Grow:
                    _animator.SetTrigger(StartGrow);
                    Progress = 0;
                    break;
                case PlantStatus.Mature:
                    Progress = 0;
                    break;
                case PlantStatus.Harvest:
                    _animator.SetTrigger(StartHarvest);
                    SetWorkState(WorkState.Idle);
                    break;
            }
        }

        protected override void WorkDone()
        {
            base.WorkDone();
            Debug.Log("OnWorkDone");
            _animator.SetTrigger(EndHarvest);
            SetCropState(PlantStatus.Mature);
            // 获得食物价值的金币
            TakeFoodValue();
            Loop += 1;
            if (Loop == CropData.LoopNum)
            {
                DespawnSelf();
            }
        }

        private void TakeFoodValue()
        {
            int num = CropData.FoodNum;
            int val = GameData.Instance.ItemDataManager.GetItemPrice(CropData.FoodItemID);
            int exp = GameData.Instance.ItemDataManager.GetItemExp(CropData.FoodItemID);
            float mul = 1.0f;
            foreach (var multiplier in CurrentCell.PlaceableData.PriceMultipliers)
            {
                mul *= multiplier;
            }

            GameData.Instance.AddCoins(Mathf.RoundToInt(num * val * mul));
            GameData.Instance.AddExp(Mathf.RoundToInt(num * exp));
        }

        protected override void Update()
        {
            base.Update();
            switch (PlantState)
            {
                case PlantStatus.Grow:
                    var grow = Progress / GrowVal;
                    _animator.SetFloat(Grow, grow);
                    break;
            }
        }
    }
}