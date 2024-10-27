using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    /// <summary>
    /// 粮仓
    /// </summary>
    public class Granary : Building
    {
        [SerializeField] private ulong MaxFoodNum = 10;
        [SerializeField] private float CoolDown = 0.3f;
        private ulong FoodValue { get; set; }
        private ulong CurrentFoodNum { get; set; }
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
            GameData.Instance.GameUI.ShowAddCoinsDelay(FoodValue, CurrentCell.Coord.Position);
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
                if (cell.CellHold.IsHolding && cell.CellHold.CurrentPlaceable is Crop
                    {
                        PlantState: PlantStatus.Harvest
                    } crop)
                {
                    if (IsCoolDown) return;
                    IsCoolDown = true;
                    TriggerBounce();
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

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add(IsCoolDown.ToString());
            output.Add(FoodValue.ToString());
            output.Add(CurrentFoodNum.ToString());
            output.Add(_timer.ToString("E"));
        }

        public override void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            base.CopyFromSavingData(output, workState, progress);
            IsCoolDown = Convert.ToBoolean(output[0]);
            FoodValue = Convert.ToUInt64(output[1]);
            CurrentFoodNum = Convert.ToUInt64(output[2]);
            _timer = Convert.ToSingle(output[3]);
        }
    }
}