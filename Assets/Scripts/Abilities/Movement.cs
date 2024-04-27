using Core;
using UnityEngine;

namespace Raccoon.Abilities
{
    public enum HeroWalkState
    {
        Idle,
        Walk
    }

    public class Movement : Ability
    {
        public float MoveSpeed;
        public float MoveThreshold;
        private Vector2 _movementVector;
        public HeroWalkState HeroWalkState;
        private static readonly int Walking = Animator.StringToHash("Walking");

        protected override void HandleInput()
        {
            base.HandleInput();
            if (CurrentInput.magnitude < MoveThreshold)
            {
                CurrentInput = Vector2.zero;
                HeroWalkState = HeroWalkState.Idle;
            }
            else
            {
                HeroWalkState = HeroWalkState.Walk;
            }
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            SetMovement();
            UpdateAnimators();
        }

        private void SetMovement()
        {
            _movementVector = MoveSpeed * CurrentInput.normalized;
            Controller.SetMovement(_movementVector);
        }

        private void UpdateAnimators()
        {
            switch (HeroWalkState)
            {
                case HeroWalkState.Idle:
                    Owner.Animator.SetBool(Walking, false);
                    break;
                case HeroWalkState.Walk:
                    Owner.Animator.SetBool(Walking, true);
                    break;
            }
        }
    }
}