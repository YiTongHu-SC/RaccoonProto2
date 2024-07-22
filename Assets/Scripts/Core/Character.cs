using UnityEngine;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        public int MaxStamina = 100;
        public bool IsTired { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsOnRest { get; private set; }
        public Tent Home { get; private set; }
        public int CurrentStamina { get; set; }
        private int RealMaxStamina { get; set; }

        public override void OnSpawn()
        {
            base.OnSpawn();
            IsTired = false;
            IsActive = false;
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

        public void TriggerTent()
        {
            Home.TriggerBounce();
        }

        public void OnBackHome()
        {
            IsOnRest = true;
            IsActive = false;
            SetVisibility(false);
            TriggerTent();
        }

        public void OnOutHome()
        {
            IsActive = true;
            SetVisibility(true);
            TriggerTent();
        }
    }
}