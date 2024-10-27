using UnityEngine;
using UnityEngine.Events;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        public int MaxStamina = 100;
        public bool IsActive { get; set; }
        public bool IsTired { get; private set; }
        public bool IsOutHome { get; private set; }
        public bool IsOnRest { get; private set; }
        public Tent Home { get; private set; }
        public int CurrentStamina { get; set; }
        private int RealMaxStamina { get; set; }

        public UnityAction<ulong> OnGotFood;
        public UnityAction<ulong> OnGotCoins;

        public override void OnSpawn()
        {
            base.OnSpawn();
            IsActive = true;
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
    }
}