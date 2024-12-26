using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PiggyState
    {
        Idle,
        Full
    }

    public class Piggy : Building
    {
        // public float GrowSpeed = 1;
        public long FullCoins = 100;
        public float HarvestDuration = 100;
        private PiggyState PiggyState { get; set; }
        private float Progress { get; set; }
        private static readonly int IsFull = Animator.StringToHash("IsFull");
        private long _totalCoins;

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetState(PiggyState.Idle);
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            // float mul = 1.0f;
            // foreach (var multiplier in CurrentCell.PlaceableData.GrowSpeedMultipliers)
            // {
            //     mul *= multiplier;
            // }

            switch (PiggyState)
            {
                case PiggyState.Idle:
                    // Progress += deltaTime * GrowSpeed * mul;
                    Progress += deltaTime;
                    if (Progress > HarvestDuration)
                    {
                        SetState(PiggyState.Full);
                    }

                    break;
            }
        }

        private void SetState(PiggyState piggyState)
        {
            PiggyState = piggyState;
            switch (piggyState)
            {
                case PiggyState.Idle:
                    PawnAnimator.SetBool(IsFull, false);
                    Progress = 0;
                    break;
                case PiggyState.Full:
                    PawnAnimator.SetBool(IsFull, true);
                    TriggerBounce();
                    SetWorkState(WorkState.Idle);
                    break;
            }
        }

        protected override void WorkDone()
        {
            AddCoins();
            base.WorkDone();
            SetState(PiggyState.Idle);
            TriggerBounce();
        }

        private void AddCoins()
        {
            _totalCoins = Convert.ToInt64(FullCoins * CurrentCell.PlaceableData.TotalPriceMultiplier);
            GameData.Instance.AddCoins(_totalCoins);
            GameData.Instance.GameUI.ShowAddCoinsDelay(_totalCoins, this.transform.position,
                GameConfig.Instance.ShowAddDelayFirst);
        }

        public override void GetSavingData(out List<string> output)
        {
            base.GetSavingData(out output);
            output.Add(PiggyState.ToString());
            output.Add(Progress.ToString("E"));
        }

        public override void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            base.CopyFromSavingData(output, workState, progress);
            Progress = Convert.ToSingle(output[1]);
            Enum.TryParse(output[0], out PiggyState piggyState);
            SetState(piggyState);
        }
    }
}