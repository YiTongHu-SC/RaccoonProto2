using System.Collections.Generic;
using Raccoon.Grid;

namespace Raccoon.Core
{
    public class BuildingBuffComponent : PlaceAbleComponent
    {
        public float Multiplier = 1f;
        private List<HexCell> Neighbours { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }

        private void AddMultipliers()
        {
            int addScope = PlaceOwner.ItemData.CanAddScope ? PlaceOwner.CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + addScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddBuildingBuffMultiplier(Owner, Multiplier);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveBuildingBuffMultiplier(Owner);
            }
        }
    }
}