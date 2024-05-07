using UnityEngine;

namespace Raccoon.Ability
{
    public class CharacterMove : CharacterAbility
    {
        [SerializeField] private float MoveSpeed = 3;
        private Vector2 _moveVector;

        public override void Init()
        {
        }

        public override void HandleInput()
        {
            _moveVector = MoveSpeed * Owner.InputManager.Move;
        }

        public override void Tick(float deltaTime)
        {
            Owner.Controller.Movement = _moveVector;
        }

        public override void FixedTick(float deltaTime)
        {
        }
    }
}