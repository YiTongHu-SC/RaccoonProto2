using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class MultiplierCropGrowComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;
        private List<HexCell> Neighbours { get; set; }

        private void AddMultipliers()
        {
            int addScope = PlaceOwner.ItemData.CanAddScope ? PlaceOwner.CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + addScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddGrowSpeedMultipliers(Owner, Multiplier);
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
                cell.PlaceableData.RemoveGrowSpeedMultipliers(Owner);
            }
        }
    }
}