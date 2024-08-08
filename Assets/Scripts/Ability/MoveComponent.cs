using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public enum MoveState
    {
        Idle,
        Move
    }

    public class MoveComponent : PawnComponent
    {
        [SerializeField] private float RootMotion = 1;
        [SerializeField] private float MoveSpeed = 3;
        private Vector2 _moveVector;
        private MoveState _currentMoveState;
        private static readonly int Idle = Animator.StringToHash("Idle");
        private static readonly int Move = Animator.StringToHash("Move");

        public override void Init()
        {
            _currentMoveState = MoveState.Idle;
        }

        public override void HandleInput()
        {
            // MoveBuff
            var currentCell = GameData.Instance.GetCell(Owner.Position);
            var moveSpeed = MoveSpeed;
            if (currentCell)
            {
                moveSpeed = MoveSpeed * currentCell.PlaceableData.TotalMoveSpeedUpMultiplier;
            }

            _moveVector = moveSpeed * Owner.InputManager.Move.normalized;
            if (_currentMoveState == MoveState.Idle && _moveVector.magnitude > RaccoonMath.Epsilon)
            {
                SetMoveState(MoveState.Move);
            }
            else if (_currentMoveState == MoveState.Move && _moveVector.magnitude < RaccoonMath.Epsilon)
            {
                Owner.Controller.Movement = Vector2.zero;
                SetMoveState(MoveState.Idle);
            }
        }

        public override void Tick(float deltaTime)
        {
            switch (_currentMoveState)
            {
                case MoveState.Idle:
                    Animator.speed = MoveSpeed;
                    break;
                case MoveState.Move:
                    Owner.Controller.Movement = _moveVector;
                    Animator.speed = _moveVector.magnitude * RootMotion;
                    break;
            }

            if (_currentMoveState == MoveState.Move)
            {
                Owner.Controller.Movement = _moveVector;
            }
        }

        public override void FixedTick(float deltaTime)
        {
        }

        private void SetMoveState(MoveState moveState)
        {
            _currentMoveState = moveState;
            switch (moveState)
            {
                case MoveState.Idle:
                    Animator.SetTrigger(Idle);
                    break;
                case MoveState.Move:
                    Animator.SetTrigger(Move);
                    break;
            }
        }
    }
}