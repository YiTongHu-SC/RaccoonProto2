using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PiggyState
    {
        Idle,
        Full
    }

    public class Piggy : Placeable
    {
        // public float GrowSpeed = 1;
        public float HarvestDuration = 100;
        public int FullCoins = 100;
        private PiggyState PiggyState { get; set; }
        private float Progress { get; set; }
        private static readonly int IsFull = Animator.StringToHash("IsFull");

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
            GameData.Instance.AddCoins(
                Mathf.RoundToInt(FullCoins * CurrentCell.PlaceableData.TotalBuildingBuffMultiplier));
        }
    }
}