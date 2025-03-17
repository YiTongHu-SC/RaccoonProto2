using Core.Input;
using Raccoon.Core;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class BirdComponent : CharacterComponent
    {
        public float MinMoveSpeed = 1.5f;
        public float MaxMoveSpeed = 2.5f;
        public float BirdWaitOnGround = 10;
        public float Startup = 1f;
        public float EndDuration = 1f;
        public float OffsetWidth = 10;
        public float OffsetHeight = 10;
        private CharacterInput _characterInput;
        private bool OnWork { get; set; }
        private float _timer;
        private HexCell _cell;
        public bool IsBirdSetUp { get; set; }
        private bool IsTriggered { get; set; }
        private static readonly int Work = Animator.StringToHash("Work");
        private static readonly int Idle = Animator.StringToHash("Idle");
        private Vector2 _runOutOffset;
        private MoveComponent _moveComponent;

        protected override void Awake()
        {
            base.Awake();
            _characterInput = GetComponent<CharacterInput>();
            _moveComponent = GetComponent<MoveComponent>();
        }

        public override void Init()
        {
            base.Init();
            Debug.Log("Bird Init");
            Animator.SetTrigger(Idle);
            _characterInput.IsWorkDone = false;
            _characterInput.IsArriveTarget = false;
            _timer = 0;
            OnWork = false;
            IsBirdSetUp = false;
            IsTriggered = false;
            _runOutOffset = new Vector2(OffsetWidth * (Random.value - 0.5f), OffsetHeight);
            _moveComponent.SetMoveSpeed(Random.Range(MinMoveSpeed, MaxMoveSpeed));
        }

        public void SetOutPosTarget()
        {
            var position = GameData.Instance.LevelDirector.EnemyManager.GetOutSidePos() + _runOutOffset;
            _characterInput.SetTargetPos(position);
        }

        public override void HandleInput()
        {
            if (!IsEnabled)
            {
                return;
            }

            if (Owner.InputManager.MainTrigger && !OnWork)
            {
                Debug.Log("BirdWork");
                OnWork = true;
                Animator.SetTrigger(Work);
            }
        }

        public override void FixedTick(float deltaTime)
        {
            if (!IsEnabled) return;
            if (!OnWork) return;

            _timer += deltaTime;

            if (_timer > Startup && !IsTriggered)
            {
                EatCrop();
            }

            if (_timer > EndDuration)
            {
                WorkDone();
            }
        }

        private void EatCrop()
        {
            IsTriggered = true;
            var coord = Owner.GetCurrentCoord();
            if (GameData.Instance.BuildingDataManager.TryGetWork(coord, out var work))
            {
                if (work is Crop crop)
                {
                    crop.KillByEnemy();
                }
            }
        }

        public override void OnTriggerPawn(Pawn origin)
        {
            base.OnTriggerPawn(origin);
            if (origin)
            {
                WorkDone();
            }
            else
            {
                if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                     RaccoonMath.IntRate))
                {
                    WorkDone();
                }
                else
                {
                    GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_InsufficientStamina");
                }
            }
        }

        private void WorkDone()
        {
            OnWork = false;
            IsBirdSetUp = false;
            _characterInput.IsArriveTarget = false;
            _characterInput.IsWorkDone = true;
            _characterInput.MainTrigger = false;
            if (_cell && _cell.CellHold != null)
            {
                _cell.CellHold.RemoveEnemy(Owner);
            }

            Owner.IsInteractable = false;

            if (GameData.Instance.IsActiveBirdClickBuff)
            {
                var coins = GameData.Instance.LevelDirector.Date * GameConfig.Instance.ClickBirdAddCoinsPerDay;
                GameData.Instance.AddCoins(coins);
                GameData.Instance.GameUI.ShowAddCoinsDelay(coins,
                    this.transform.position + CharacterOwner.ShowTipOffset * Vector3.up);
            }

            GameEvent.Instance.UpdateAttackBirdEvent.RaiseEvent();
        }

        public void BirdSetUp()
        {
            IsBirdSetUp = true;
            var cord = Owner.GetCurrentCoord();
            _cell = GameData.Instance.GetCell(cord);
            _cell.CellHold.AddEnemy(Owner);
        }
    }
}