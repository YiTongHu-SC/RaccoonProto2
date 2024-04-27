using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Matrix;
using Raccoon.Abilities;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Rendering.Universal;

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