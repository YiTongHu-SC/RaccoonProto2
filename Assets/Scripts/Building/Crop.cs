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
        public int GrowSpeed;
        public int SeedVal { get; private set; }
        public int GrowVal { get; private set; }
        public int HarvestVal { get; private set; }

        private PlantStatus PlantState { get; set; }
        private float Progress { get; set; }
        private SpriteResolver _spriteResolver;
        public CropData CropData { get; private set; }
        private int Loop { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _spriteResolver = GetComponentInChildren<SpriteResolver>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            Loop = 0;
            SetWorkState(WorkState.Done);
            SetCropState(PlantStatus.Init);
            GameEvent.Instance.TouchGroundEvent.EventRaised += UpdateTouchStatus;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameEvent.Instance.TouchGroundEvent.EventRaised -= UpdateTouchStatus;
        }

        private void UpdateTouchStatus(Vector3 position)
        {
            HexCoordinates coord = HexCoordinates.FromPosition(position);
            SetOutline(Equals(this.CellHold.Cell.Coord, coord));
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
                    _spriteResolver.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    break;
                case PlantStatus.Grow:
                    Progress = 0;
                    _spriteResolver.SetCategoryAndLabel("Grow", ItemData.ItemID.ToString());
                    TriggerBounce();
                    break;
                case PlantStatus.Ripe:
                    Progress = 0;
                    _spriteResolver.SetCategoryAndLabel("Ripe", ItemData.ItemID.ToString());
                    TriggerBounce();
                    break;
                case PlantStatus.Harvest:
                    _spriteResolver.SetCategoryAndLabel("Harvest", ItemData.ItemID.ToString());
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
            Loop += 1;
            if (Loop == CropData.LoopNum)
            {
                KillSelfDelay(0.5f);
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