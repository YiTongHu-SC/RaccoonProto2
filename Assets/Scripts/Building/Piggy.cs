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
        public float GrowSpeed;
        public float HarvestVal;
        public int FullCoins = 100;
        private Animator _animator;
        private PiggyState PiggyState { get; set; }
        private float Progress { get; set; }
        private static readonly int IsFull = Animator.StringToHash("IsFull");

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetState(PiggyState.Idle);
            SetWorkState(WorkState.Done);
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            float mul = 1.0f;
            foreach (var multiplier in CurrentCell.PlaceableData.GrowSpeedMultipliers)
            {
                mul *= multiplier;
            }

            switch (PiggyState)
            {
                case PiggyState.Idle:
                    Progress += deltaTime * GrowSpeed * mul;
                    if (Progress > HarvestVal)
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
                    _animator.SetBool(IsFull, false);
                    Progress = 0;
                    break;
                case PiggyState.Full:
                    _animator.SetBool(IsFull, true);
                    SetWorkState(WorkState.Idle);
                    break;
            }
        }

        protected override void WorkDone()
        {
            base.WorkDone();
            SetState(PiggyState.Idle);
            AddCoins();
        }

        private void AddCoins()
        {
            GameData.Instance.AddCoins(Mathf.RoundToInt(FullCoins));
        }
    }
}