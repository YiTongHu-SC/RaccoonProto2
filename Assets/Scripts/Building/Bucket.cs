using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Bucket : Placeable
    {
        public float WorkDuration;
        private float Timer { get; set; }
        private int FoodValue { get; set; }
        private bool IsWorking { get; set; }

        public override void OnPlacePawn()
        {
            base.OnPlacePawn();
            IsWorking = false;
            Timer = 0;
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            if (IsWorking)
            {
                Timer += deltaTime;
                if (Timer > WorkDuration)
                {
                    Timer = 0;
                    IsWorking = false;
                    GameData.Instance.AddCoins(FoodValue);
                    GameData.Instance.GameUI.ShowAddCoins(FoodValue, CurrentCell.Coord.Position);
                }
            }
            else
            {
                CheckCrop();
            }
        }

        private void CheckCrop()
        {
            var neighbours = CurrentCell.GetNeighbours(ItemData.Scope);
            foreach (var cell in neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop crop)
                {
                    if (crop.WorkState == WorkState.Idle)
                    {
                        FoodValue = 2 * crop.GetFoodValue();
                        crop.TakeFoodOnly();
                        IsWorking = true;
                        return;
                    }
                }
            }
        }
    }
}