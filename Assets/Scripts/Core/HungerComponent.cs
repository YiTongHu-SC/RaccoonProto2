using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class HungerComponent : HeroAbility
    {
        public int MaxHunger;
        public int CurrentHunger { get; private set; }
        public int LossHunger;
        public int LossHealth;

        public float LossDuration;
        private float _timer;
        private float _healthTimer;

        public override void Initialization()
        {
            base.Initialization();
            CurrentHunger = MaxHunger;
        }

        public void AddSatiety(int val)
        {
            CurrentHunger += val;
            CurrentHunger = Mathf.Clamp(CurrentHunger, 0, MaxHunger);
            GameEvent.Instance.UpdateHungerEvent.RaiseEvent((float)CurrentHunger / MaxHunger);
        }

        public override void FixedProcessAbility()
        {
            base.FixedProcessAbility();
            _timer += Time.fixedDeltaTime;
            if (_timer > LossDuration)
            {
                AddSatiety(-LossHunger);
                _timer = 0;
            }

            if (CurrentHunger == 0)
            {
                _healthTimer += Time.fixedDeltaTime;
                if (_healthTimer > LossDuration)
                {
                    _healthTimer = 0;
                    Owner.Health.AddHealth(-LossHealth);
                }
            }
        }
    }
}