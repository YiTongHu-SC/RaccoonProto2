using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddCropValComponent : PlaceAbleComponent
    {
        public float Addon = 1;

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
                cell.PlaceableData.AddPriceAddon(Owner, Addon);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemovePriceAddon(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}