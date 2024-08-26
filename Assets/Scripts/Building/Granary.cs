using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 粮仓
    /// </summary>
    public class Granary : Placeable
    {
        [SerializeField] private int MaxFoodNum = 10;
        [SerializeField] private float CoolDown = 0.3f;
        private int FoodValue { get; set; }
        private int CurrentFoodNum { get; set; }
        private bool IsCoolDown { get; set; }
        private float _timer;

        public override void OnPlacePawn()
        {
            base.OnPlacePawn();
            SetWorkState(WorkState.Done);
            FoodValue = 0;
            CurrentFoodNum = 0;
            IsCoolDown = false;
            _timer = 0;
        }

        protected override void WorkDone()
        {
            base.WorkDone();
            TriggerBounce();
            GameData.Instance.AddCoins(FoodValue);
            GameData.Instance.GameUI.ShowAddCoins(FoodValue, CurrentCell.Coord.Position);
            FoodValue = 0;
            CurrentFoodNum = 0;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (WorkState == WorkState.Idle) return;

            if (IsCoolDown)
            {
                _timer += deltaTime;
                if (_timer > CoolDown)
                {
                    IsCoolDown = false;
                    _timer = 0;
                }
            }

            if (IsCoolDown) return;
            var neighbours = CurrentCell.GetNeighbours(ItemData.Scope + CurrentCell.PlaceableData.TotalScope);
            foreach (var cell in neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop crop)
                {
                    if (crop.PlantState == PlantStatus.Harvest)
                    {
                        if (IsCoolDown) return;
                        IsCoolDown = true;
                        crop.TakeFoodOnly();
                        FoodValue += crop.GetFoodValue();
                        CurrentFoodNum += crop.FoodNum;
                        if (CurrentFoodNum >= MaxFoodNum)
                        {
                            ResetWork();
                            return;
                        }
                    }
                }
            }
        }
    }
}