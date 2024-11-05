using UnityEngine;

namespace Raccoon.Core
{
    public class RefuseWell : PlaceAbleComponent
    {
        [SerializeField] public float RefuseRate = 0.05f;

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
                cell.PlaceableData.AddBuildingSpecialParameter(Owner, RefuseRate);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveBuildingSpecialParameter(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}