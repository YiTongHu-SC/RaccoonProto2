using System;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class WorkComponent : CharacterComponent
    {
        [SerializeField] private float RainBuffMultiplier = 1;
        [SerializeField] private float Startup;
        [SerializeField] private float Cooldown;
        [SerializeField] private float WorkForce;
        private static readonly int Work = Animator.StringToHash("Work");
        private IOnDoWork _onDoWork;
        private bool IsWork { get; set; }
        private float _timer;
        private bool IsCooldown { get; set; }
        private bool OnWork { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _onDoWork = GetComponent<IOnDoWork>();
        }

        public override void Init()
        {
            base.Init();
            IsWork = false;
            ResetComponent();
            _onDoWork?.SetOwner(this);
        }

        public override void HandleInput()
        {
            if (!IsEnabled || IsCooldown)
            {
                return;
            }

            IsWork = Owner.InputManager.MainTrigger;
            if (IsWork && !OnWork)
            {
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
            _onDoWork?.Execute();
            var coord = Owner.GetCurrentCoord();
            if (GameData.Instance.BuildingDataManager.TryGetWork(coord, out var work))
            {
                var currentCell = GameData.Instance.GetCell(Owner.Position);
                var multiplier = currentCell.PlaceableData.TotalWorkSpeedUpMultiplier;
                var workForce = (int)(RaccoonMath.IntRate * WorkForce);
                var realWorkForce = Mathf.RoundToInt(workForce * multiplier);
                var rainBuffMultiplier = GameData.Instance.IsOnRain ? RainBuffMultiplier : 1;
                work.DoWork((int)(realWorkForce * rainBuffMultiplier));
                CharacterOwner.AddStamina(-workForce);
            }

            _onDoWork?.ResetComponent();
        }

        protected override void ResetComponent()
        {
            base.ResetComponent();
            _timer = 0;
            IsCooldown = false;
            OnWork = false;
        }
    }
}