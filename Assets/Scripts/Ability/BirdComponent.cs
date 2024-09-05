using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class BirdComponent : CharacterComponent
    {
        public float Startup = 1f;
        public float Cooldown = 1f;
        private CharacterInput _characterInput;
        public bool IsWork { get; set; }
        private bool OnWork { get; set; }
        private float _timer;
        private bool IsCooldown { get; set; }

        private static readonly int Work = Animator.StringToHash("Work");
        private static readonly int Idle = Animator.StringToHash("Idle");
        private bool IsWorkTriggered { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _characterInput = GetComponent<CharacterInput>();
        }

        public override void Init()
        {
            base.Init();
            Debug.Log("Bird Init");
            _characterInput.IsWorkDone = false;
            _characterInput.IsArriveTarget = false;
            IsWorkTriggered = false;
            ResetComponent();
        }

        public void SetOutPosTarget()
        {
            var position = GameData.Instance.LevelDirector.EnemyManager.GetOutSidePos();
            _characterInput.SetTargetPos(position);
        }

        public override void HandleInput()
        {
            if (!IsEnabled)
            {
                return;
            }

            IsWork = Owner.InputManager.Work;
            if (IsWork && !OnWork)
            {
                Debug.Log("Work");
                OnWork = true;
                Animator.SetTrigger(Work);
            }
        }

        public override void FixedTick(float deltaTime)
        {
            if (!IsEnabled)
            {
                return;
            }

            if (!OnWork)
            {
                return;
            }

            _timer += deltaTime;
            if (!IsCooldown)
            {
                if (_timer > Startup)
                {
                    TryWork();
                }
            }

            if (_timer > Startup + Cooldown)
            {
                ResetComponent();
            }
        }

        private void TryWork()
        {
            Debug.Log("Bird TryWork");
            IsCooldown = true;
            IsWorkTriggered = true;
            var coord = Owner.GetCurrentCoord();
            if (GameData.Instance.BuildingDataManager.TryGetWork(coord, out var work))
            {
                if (work is Crop crop)
                {
                    crop.KillByEnemy();
                }
            }
        }

        protected override void ResetComponent()
        {
            base.ResetComponent();
            _timer = 0;
            IsCooldown = false;
            OnWork = false;
            // Animator.SetTrigger(Idle);
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            if (!IsWorkTriggered || _characterInput.IsWorkDone) return;
            var coord = Owner.GetCurrentCoord();
            if (!GameData.Instance.BuildingDataManager.TryGetWork(coord, out var work))
            {
                _characterInput.IsWorkDone = true;
                Debug.Log("Bird IsWorkDone");
            }
        }

        public override void OnTriggerPawn()
        {
            base.OnTriggerPawn();
            if (GameData.Instance.TryCostStamina(GameConfig.Instance.ClickStamina *
                                                 RaccoonMath.IntRate))
            {
                _characterInput.IsWorkDone = true;
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_InsufficientStamina");
            }
        }
    }
}