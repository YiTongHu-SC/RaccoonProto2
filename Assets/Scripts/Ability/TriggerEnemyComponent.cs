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
        private bool IsCooldown { get; set; }
        private int _realWorkForce;
        private FindPathComponent _findPathComponent;

        public override void Init()
        {
            base.Init();
            IsWork = false;
            ResetComponent();
            _realWorkForce = Mathf.RoundToInt(RaccoonMath.IntRate * WorkForce);
            _findPathComponent = GetComponent<FindPathComponent>();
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
            if (_findPathComponent.CurrentTarget && _findPathComponent.CurrentTarget.IsInteractable)
            {
                _findPathComponent.CurrentTarget.OnTriggerPawn(Owner);
                CharacterOwner.AddStamina(-_realWorkForce);
            }

            CharacterOwner.InputManager.ResetBehaviours();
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