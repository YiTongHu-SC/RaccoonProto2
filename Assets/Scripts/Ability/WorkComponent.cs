using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class WorkComponent : CharacterComponent
    {
        [SerializeField] private float Startup;
        [SerializeField] private float Cooldown;
        [SerializeField] private int WorkForce;
        private static readonly int Work = Animator.StringToHash("Work");
        private bool IsWork { get; set; }
        private float _timer;
        private bool IsCooldown { get; set; }
        private bool OnWork { get; set; }

        public override void Init()
        {
            base.Init();
            IsWork = false;
            ResetComponent();
        }

        public override void HandleInput()
        {
            if (!IsEnabled || IsCooldown)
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

        public override void Tick(float deltaTime)
        {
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
            IsCooldown = true;
            var coord = Owner.GetCurrentCoord();
            if (GameData.Instance.BuildingDataManager.TryGetWork(coord, out var work))
            {
                var multiplier = GameData.Instance.GetCell(Owner.Position).PlaceableData
                    .GetTotalWorkSpeedUpMultiplier();
                var realWorkForce = Mathf.RoundToInt(RaccoonMath.IntRate * WorkForce * multiplier);
                work.DoWork(realWorkForce);
                CharacterOwner.AddStamina(-realWorkForce);
            }
        }

        public override void ResetComponent()
        {
            base.ResetComponent();
            _timer = 0;
            IsCooldown = false;
            OnWork = false;
        }
    }
}