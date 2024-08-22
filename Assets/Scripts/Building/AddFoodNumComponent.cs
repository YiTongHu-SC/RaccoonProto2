using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddFoodNumComponent : PlaceAbleComponent
    {
        public int Addon = 1;
        private List<HexCell> Neighbours { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            AddAddons();
        }

        private void AddAddons()
        {
            int addScope = PlaceOwner.ItemData.CanAddScope ? PlaceOwner.CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + addScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddFoodNumAddon(Owner, Addon);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveFoodNumAddon(Owner);
            }
        }
    }
}