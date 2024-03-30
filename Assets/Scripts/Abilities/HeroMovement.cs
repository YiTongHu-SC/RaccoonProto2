using Core;
using UnityEngine;

namespace Raccoon.Abilities
{
    public class HeroMovement : HeroAbility
    {
        public float MoveSpeed;
        public float MoveThreshold;
        private Vector2 _movementVector;

        protected override void HandleInput()
        {
            base.HandleInput();
            if (CurrentInput.magnitude < MoveThreshold)
            {
                CurrentInput = Vector2.zero;
                Owner.HeroWalkState = HeroWalkState.Idle;
            }
            else
            {
                Owner.HeroWalkState = HeroWalkState.Walk;
            }
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            SetMovement();
        }

        private void SetMovement()
        {
            _movementVector = MoveSpeed * CurrentInput.normalized;

            Controller.SetMovement(_movementVector);
        }
    }
}