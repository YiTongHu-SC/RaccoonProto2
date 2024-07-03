using System;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Ability
{
    public class CharacterComponent : PawnComponent
    {
        protected Character CharacterOwner;

        private void Awake()
        {
            TryGetComponent(out CharacterOwner);
        }

        public override void HandleInput()
        {
        }

        public override void Tick(float deltaTime)
        {
        }

        public override void FixedTick(float deltaTime)
        {
        }
    }
}