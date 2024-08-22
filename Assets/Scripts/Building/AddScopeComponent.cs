using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddScopeComponent : PlaceAbleComponent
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
                cell.PlaceableData.AddScope(Owner, Addon);
            }

            RefreshNeighbourBuildings(PlaceOwner.ItemData.Scope + addScope);
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveScopeAddon(Owner);
            }
        }
    }
}