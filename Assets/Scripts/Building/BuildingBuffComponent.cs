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
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + PlaceOwner.CurrentCell.PlaceableData.TotalScope);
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