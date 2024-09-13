using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class DerrickBuilding : PlaceAbleComponent
    {
        [SerializeField] private float SpeedUp = 0.2f;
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
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddBuildingSpecialParameter(Owner, SpeedUp);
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