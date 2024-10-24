using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class RefuseWell : PlaceAbleComponent
    {
        [SerializeField] public float RefuseRate = 0.05f;

        private List<HexCell> Neighbours { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
        }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            int addScope = PlaceOwner.ItemData.CanAddScope ? PlaceOwner.CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + addScope);
            var currentRefuseRate = RefuseRate * PlaceOwner.CurrentCell.PlaceableData.TotalBuildingBuffMultiplier;
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddBuildingSpecialParameter(Owner, currentRefuseRate);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in Neighbours)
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