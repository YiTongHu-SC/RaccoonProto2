using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 酿酒桶
    /// 自动收取附近作物，经过一段时间发酵后，价值提升
    /// </summary>
    public class Bucket : Placeable
    {
        [SerializeField] private int MaxFoodNum = 10;

        [Tooltip("发酵时长")] //
        [SerializeField]
        private float WorkDuration;

        [SerializeField] private float CoolDown = 0.3f;
        [SerializeField] private float BaseValueMultiplier = 2;
        private float WorkTimer { get; set; }
        private bool IsWorking { get; set; }
        private int FoodValue { get; set; }
        private bool IsCoolDown { get; set; }
        private int CurrentFoodNum { get; set; }
        private float CoolDownTimer { get; set; }

        public override void OnPlacePawn()
        {
            base.OnPlacePawn();
            IsWorking = false;
            WorkTimer = 0;
            FoodValue = 0;
            IsCoolDown = false;
            CoolDownTimer = 0;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (IsWorking)
            {
                WorkTimer += deltaTime;
                if (WorkTimer > WorkDuration)
                {
                    WorkTimer = 0;
                    IsWorking = false;
                    TriggerBounce();
                    GameData.Instance.AddCoins(FoodValue);
                    GameData.Instance.GameUI.ShowAddCoins(FoodValue, CurrentCell.Coord.Position);
                }
            }
            else
            {
                if (IsCoolDown)
                {
                    CoolDownTimer += deltaTime;
                    if (CoolDownTimer > CoolDown)
                    {
                        IsCoolDown = false;
                        CoolDownTimer = 0;
                    }
                }

                GetCrop();
            }
        }

        private void GetCrop()
        {
            if (IsCoolDown) return;
            var neighbours = CurrentCell.GetNeighbours(ItemData.Scope + CurrentCell.PlaceableData.TotalScope);
            foreach (var cell in neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop
                    {
                        PlantState: PlantStatus.Harvest
                    } crop)
                {
                    if (IsCoolDown) return;
                    IsCoolDown = true;
                    crop.TakeFoodOnly();
                    CurrentFoodNum += crop.FoodNum;
                    var value = BaseValueMultiplier * crop.GetFoodValue() *
                                CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
                    FoodValue += Mathf.RoundToInt(value);
                    if (CurrentFoodNum >= MaxFoodNum)
                    {
                        IsWorking = true;
                        return;
                    }
                }
            }
        }
    }
}