using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class CharacterWork : CharacterAbility
    {
        [SerializeField] private float Startup;
        [SerializeField] private float Cooldown;
        [SerializeField] private int WorkForce;
        private bool IsWork { get; set; }
        private float _timer;
        private bool IsCooldown { get; set; }
        private bool OnWork { get; set; }

        public override void Init()
        {
            base.Init();
            IsWork = false;
            IsCooldown = false;
            _timer = 0;
            OnWork = false;
        }

        public override void HandleInput()
        {
            if (!IsEnabled || IsCooldown)
            {
                return;
            }

            IsWork = Owner.InputManager.Work;
            if (IsWork)
            {
                Debug.Log("Work");
                OnWork = true;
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
                ResetAbility();
            }
        }

        private void TryWork()
        {
            IsCooldown = true;
            var coord = Owner.GetCurrentCoord();
            if (GameData.Instance.GameCoord.TryGetWorks(coord, out var works))
            {
                foreach (var work in works)
                {
                    work.DoWork(WorkForce);
                }
            }
        }

        public override void ResetAbility()
        {
            base.ResetAbility();
            IsCooldown = false;
            OnWork = false;
        }
    }
}