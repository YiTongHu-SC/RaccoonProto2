using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlaceAbleComponent : PawnComponent
    {
        protected Placeable PlaceOwner { get; private set; }

        public override void SetOwner(Pawn pawn)
        {
            base.SetOwner(pawn);
            PlaceOwner = (Placeable)Owner;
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