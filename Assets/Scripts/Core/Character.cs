using System.Collections.Generic;
using System.Linq;
using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class Character : Pawn
    {
        private List<CharacterAbility> Abilities { get; set; }

        protected override void Awake()
        {
            base.Awake();
        }

        protected override void Init()
        {
            base.Init();
            Abilities = GetComponents<CharacterAbility>().ToList();

            foreach (var ability in Abilities)
            {
                ability.Init();
                ability.SetOwner(this);
            }
        }

        protected override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            foreach (var ability in Abilities)
            {
                ability.FixedTick(deltaTime);
            }
        }

        protected override void Update()
        {
            base.Update();
            foreach (var ability in Abilities)
            {
                ability.HandleInput();
            }

            foreach (var ability in Abilities)
            {
                ability.Tick(Time.deltaTime);
            }
        }
    }
}