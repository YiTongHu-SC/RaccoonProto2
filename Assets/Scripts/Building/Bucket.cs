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
            IsWorking = true;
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
                ChecCrop();
            }
        }

        private void ChecCrop()
        {
            var neighbours = CurrentCell.GetNeighbours(ItemData.Scope);
            foreach (var cell in neighbours)
            {
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop crop)
                {
                    if (crop.WorkState == WorkState.Idle)
                    {
                        crop.DoWork(999);
                        FoodValue = crop.GetFoodValue();
                        return;
                    }
                }
            }
        }
    }
}