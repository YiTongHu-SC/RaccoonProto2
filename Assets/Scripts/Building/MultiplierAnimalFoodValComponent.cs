using UnityEngine;

namespace Raccoon.Core
{
    public class MultiplierAnimalFoodValComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.3f;

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
        }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.AddAnimalFoodPriceMultiplier(Owner, Multiplier);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveAnimalFoodPriceMultiplier(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}