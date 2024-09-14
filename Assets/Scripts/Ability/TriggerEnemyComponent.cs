using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class TriggerEnemyComponent : CharacterComponent
    {
        [SerializeField] private float Startup = 1;
        [SerializeField] private float Cooldown = 2;
        [SerializeField] private float WorkForce = 1;
        private float _timer;
        private static readonly int Work = Animator.StringToHash("Work");
        public bool OnWork { get; set; }
        private bool IsWork { get; set; }
        private bool IsTriggered { get; set; }

        public override void Init()
        {
            base.Init();
            _timer = 0;
            IsTriggered = false;
            OnWork = false;
        }

        public override void HandleInput()
        {
            if (!IsEnabled)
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
            base.Tick(deltaTime);
            if (!OnWork) return;
            _timer += deltaTime;
            if (_timer > Startup && !IsTriggered)
            {
                TryWork();
            }

            if (_timer > Cooldown)
            {
                ResetComponent();
            }
        }

        private void TryWork()
        {
            IsTriggered = true;
            var coord = Owner.GetCurrentCoord();
            var cell = GameData.Instance.GetCell(coord);
            if (cell.CellHold.HasEnemy)
            {
                var multiplier = GameData.Instance.GetCell(Owner.Position).PlaceableData
                    .TotalWorkSpeedUpMultiplier;
                var realWorkForce = Mathf.RoundToInt(RaccoonMath.IntRate * WorkForce * multiplier);
                cell.CellHold.Enemies[0].OnTriggerPawn();
                CharacterOwner.AddStamina(-realWorkForce);
            }

            CharacterOwner.InputManager.IsFindTarget = false;
        }

        protected override void ResetComponent()
        {
            base.ResetComponent();
            _timer = 0;
            IsTriggered = false;
            OnWork = false;
        }
    }
}