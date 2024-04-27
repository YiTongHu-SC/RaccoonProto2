using Core;
using UnityEngine;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(HungerAbility))]
    public class Hero : Pawn
    {
        public HungerAbility Hunger { get; set; }

        protected override void Awake()
        {
            base.Awake();
            Hunger = FindAbility<HungerAbility>();
        }
    }
}