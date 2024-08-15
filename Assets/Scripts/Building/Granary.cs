using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Granary : Placeable
    {
        [SerializeField] private int MaxFoodNum = 10;
        private int FoodValue { get; set; }
        private int CurrentFoodNum { get; set; }

        public override void OnPlacePawn()
        {
            base.OnPlacePawn();
            SetWorkState(WorkState.Done);
            FoodValue = 0;
            CurrentFoodNum = 0;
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

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            if (WorkState == WorkState.Idle) return;
            var neighbours = CurrentCell.GetNeighbours(ItemData.Scope + CurrentCell.PlaceableData.TotalScope);
            foreach (var cell in neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop crop)
                {
                    if (crop.WorkState == WorkState.Idle)
                    {
                        // TODO: 加一个短CD，一段一段地收作物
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