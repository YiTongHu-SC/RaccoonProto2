using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;

namespace Raccoon.Core
{
    public class MultiplierWorkSpeedUpComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;
        private List<HexCell> Neighbours { get; set; }

        private void AddMultipliers()
        {
            Neighbours =
                PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope +
                                                     PlaceOwner.CurrentCell.PlaceableData.TotalScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddWorkSpeedUpMultipliers(Owner, Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveWorkSpeedUpMultipliers(Owner);
            }
        }
    }
}