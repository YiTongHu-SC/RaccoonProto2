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
        [Range(0, 1)] [SerializeField] private float SpeedUpEfficiency = 1;
        [SerializeField] private bool HasMoveSpeedUpMultiplier = true;
        [SerializeField] private bool HasRainDeBuff = true;
        [SerializeField] private float RootMotion = 1;
        [SerializeField] private float MoveSpeed = 3;
        private Vector2 _moveVector;
        public MoveState CurrentMoveState { get; private set; }
        private static readonly int Idle = Animator.StringToHash("Idle");
        private static readonly int Move = Animator.StringToHash("Move");

        public override void Init()
        {
            CurrentMoveState = MoveState.Idle;
        }

        public void SetMoveSpeed(float moveSpeed)
        {
            MoveSpeed = moveSpeed;
        }

        public override void HandleInput()
        {
            // MoveBuff
            var currentCell = GameData.Instance.GetCell(Owner.Position);
            var moveSpeed = MoveSpeed;
            if (currentCell && HasMoveSpeedUpMultiplier)
            {
                var totalMoveSpeedUp = HasRainDeBuff
                    ? currentCell.PlaceableData.TotalMoveSpeedUpMultiplier * currentCell.PlaceableData.RainDeBuff
                    : currentCell.PlaceableData.TotalMoveSpeedUpMultiplier;
                var multiplier = Mathf.Lerp(1, totalMoveSpeedUp, SpeedUpEfficiency);
                moveSpeed = MoveSpeed * multiplier;
            }

            _moveVector = moveSpeed * Owner.InputManager.Move.normalized;
            if (CurrentMoveState == MoveState.Idle && _moveVector.magnitude > RaccoonMath.Epsilon)
            {
                SetMoveState(MoveState.Move);
            }
            else if (CurrentMoveState == MoveState.Move && _moveVector.magnitude < RaccoonMath.Epsilon)
            {
                Owner.Controller.Movement = Vector2.zero;
                SetMoveState(MoveState.Idle);
            }
        }

        public override void Tick(float deltaTime)
        {
            switch (CurrentMoveState)
            {
                case MoveState.Idle:
                    Animator.speed = MoveSpeed;
                    break;
                case MoveState.Move:
                    Owner.Controller.Movement = _moveVector;
                    Animator.speed = _moveVector.magnitude * RootMotion;
                    break;
            }

            if (CurrentMoveState == MoveState.Move)
            {
                Owner.Controller.Movement = _moveVector;
            }
        }

        public override void FixedTick(float deltaTime)
        {
        }

        private void SetMoveState(MoveState moveState)
        {
            CurrentMoveState = moveState;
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