using UnityEngine;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        public int MaxStamina = 100;
        public bool IsTired { get; private set; }
        public Tent Home { get; private set; }
        public int CurrentStamina { get; set; }
        private int RealMaxStamina { get; set; }

        public override void OnSpawn()
        {
            base.OnSpawn();
            IsTired = false;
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
            }
        }

        public void TriggerTent()
        {
            Home.TriggerBounce();
        }
    }
}