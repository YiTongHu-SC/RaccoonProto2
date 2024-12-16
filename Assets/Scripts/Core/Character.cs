using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Events;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        public int MaxStamina = 100;
        public bool IsBaseActive { get; set; }
        public bool IsRainActive { get; set; }
        public bool IsDayActive { get; set; }
        public bool IsTired { get; private set; }
        public bool IsOutHome { get; private set; }
        public bool IsOnRest { get; private set; }
        public Tent Home { get; private set; }
        public int CurrentStamina { get; set; }
        private int RealMaxStamina { get; set; }
        private HitBox _hitBox;
        private float _checkTimer;

        protected override void Init()
        {
            base.Init();
            _hitBox = GetComponentInChildren<HitBox>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            IsBaseActive = true;
            IsRainActive = true;
            IsDayActive = true;
            IsTired = false;
            IsOutHome = false;
            IsOnRest = false;
            RealMaxStamina = MaxStamina * RaccoonMath.IntRate;
            CurrentStamina = RealMaxStamina;
        }

        public void SetHome(Tent tent)
        {
            Home = tent;
        }

        public void AddStamina(int workForce)
        {
            CurrentStamina += workForce;
            CurrentStamina = Mathf.Clamp(CurrentStamina, 0, RealMaxStamina);
            if (CurrentStamina == 0)
            {
                IsTired = true;
            }
            else if (CurrentStamina == RealMaxStamina)
            {
                IsTired = false;
                IsOnRest = false;
            }
        }

        public void SetStamina(int stamina)
        {
            CurrentStamina = stamina;
            if (CurrentStamina == 0)
            {
                IsTired = true;
            }
            else if (CurrentStamina == RealMaxStamina)
            {
                IsTired = false;
                IsOnRest = false;
            }
        }

        private void TriggerTent()
        {
            Home.TriggerBounce();
        }

        public void OnBackHome()
        {
            IsOnRest = true;
            IsOutHome = false;
            SetVisibility(false);
            TriggerTent();
        }

        public void OnOutHome()
        {
            IsOutHome = true;
            SetVisibility(true);
            TriggerTent();
        }

        public override void SetVisibility(bool visible)
        {
            base.SetVisibility(visible);
            switch (visible)
            {
                case true when _hitBox:
                    _hitBox.OpenHitBox();
                    break;
                case false when _hitBox:
                    _hitBox.CLoseHitBox();
                    break;
            }
        }

        public override void Tick(float deltaTime)
        {
            base.Tick(deltaTime);
            // 每秒检查，减小计算量
            _checkTimer += deltaTime;
            if (_checkTimer < RaccoonMath.CHECK_INTERVAL) return;
            _checkTimer = 0;
            if (Home)
            {
                if (GameData.Instance.IsOnRain && !Home.HasUmbrella)
                {
                    IsRainActive = false;
                }
                else
                {
                    IsRainActive = true;
                }
            }
        }
    }
}