using System.Collections.Generic;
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



        protected virtual void OnAddBuff()
        {
        }

        protected virtual void OnRemoveBuff()
        {
        }

        public override void OnRefresh()
        {
            if (PlaceOwner.IsDead) return;
            base.OnRefresh();
            OnRemoveBuff();
            OnAddBuff();
        }

        public virtual void GetPlaceableParameters(out List<string> output)
        {
            output = new List<string>();
        }

        public virtual void LoadPlaceableParameters(List<string> output)
        {
        }
    }
}