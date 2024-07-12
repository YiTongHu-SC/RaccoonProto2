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
        Mature,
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
        private Animator _animator;
        private SpriteResolver _spriteResolver;
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        public CropData CropData { get; private set; }
        private int Loop { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
            _spriteResolver = GetComponentInChildren<SpriteResolver>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetWorkState(WorkState.Done);
            Loop = 0;
            Progress = 0;
            PlantState = PlantStatus.Init;
            _spriteResolver.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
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
                case PlantStatus.Init:
                    _spriteResolver.SetCategoryAndLabel("Init", ItemData.ItemID.ToString());
                    Progress = 0;
                    break;
                case PlantStatus.Grow:
                    _animator.SetTrigger(Bounce);
                    _spriteResolver.SetCategoryAndLabel("Grow", ItemData.ItemID.ToString());
                    Progress = 0;
                    break;
                case PlantStatus.Mature:
                    _animator.SetTrigger(Bounce);
                    _spriteResolver.SetCategoryAndLabel("Ripe", ItemData.ItemID.ToString());
                    Progress = 0;
                    break;
                case PlantStatus.Harvest:
                    _animator.SetTrigger(Bounce);
                    _spriteResolver.SetCategoryAndLabel("Harvest", ItemData.ItemID.ToString());
                    SetWorkState(WorkState.Idle);
                    break;
            }
        }

        protected override void WorkDone()
        {
            base.WorkDone();
            Debug.Log("OnWorkDone");
            _spriteResolver.SetCategoryAndLabel("Ripe", ItemData.ItemID.ToString());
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
        }
    }
}