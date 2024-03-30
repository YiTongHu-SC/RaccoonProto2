using Core;
using UnityEngine;

namespace Raccoon.Abilities
{
    public class HeroMovement : HeroAbility
    {
        public float MoveSpeed;
        private Vector2 _currentInput;
        private Vector2 _movementVector;

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            SetMovement();
        }

        private void SetMovement()
        {
            _movementVector = Vector2.zero;
            _currentInput = Vector2.zero;

            _currentInput.x = HorizontalInput;
            _currentInput.y = VerticalInput;

            _movementVector = MoveSpeed * _currentInput.normalized;

            Controller.SetMovement(_movementVector);
        }
    }
}