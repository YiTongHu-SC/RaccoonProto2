using System.Collections.Generic;
using Raccoon.Grid;

namespace Raccoon.Core
{
    public class BuildingBuffComponent : PlaceAbleComponent
    {
        public float Multiplier = 1f;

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
                cell.PlaceableData.AddBuildingBuffMultiplier(Owner, Multiplier);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveBuildingBuffMultiplier(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}