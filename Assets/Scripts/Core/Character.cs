using UnityEngine;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        public int MaxStamina = 100;
        public bool IsTired { get; private set; }
        public Tent Home { get; private set; }
        public int CurrentStamina { get; set; }

        public override void OnSpawn()
        {
            base.OnSpawn();
            IsTired = false;
            CurrentStamina = MaxStamina;
        }

        public void SetHome(Tent tent)
        {
            Home = tent;
        }

        public void AddStamina(int workForce)
        {
            CurrentStamina += workForce;
            CurrentStamina = Mathf.Clamp(CurrentStamina, 0, MaxStamina);
            if (CurrentStamina == 0)
            {
                IsTired = true;
            }
            else if (CurrentStamina == MaxStamina)
            {
                IsTired = false;
            }
        }
    }
}