using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddScopeComponent : PlaceAbleComponent
    {
        public int Addon = 1;
        private List<HexCell> Neighbours { get; set; }
        private bool IsDead { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            AddAddons();
        }

        private void AddAddons()
        {
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddScope(Owner, Addon);
            }

            RefreshNeighbourBuildings(PlaceOwner.ItemData.Scope);
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            RefreshNeighbourBuildings(PlaceOwner.ItemData.Scope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveScopeAddon(Owner);
            }
        }
    }
}