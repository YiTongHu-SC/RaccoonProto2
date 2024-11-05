using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddBuildingComponent : PlaceAbleComponent
    {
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
                cell.CellHold.AddPlaceable(PlaceOwner);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in Neighbours)
            {
                cell.CellHold.RemovePlaceable(PlaceOwner);
            }
        }
    }
}