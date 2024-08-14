using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddCropValComponent : PlaceAbleComponent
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
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope +
                                                              PlaceOwner.CurrentCell.PlaceableData.TotalScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddPriceAddon(Owner, Addon);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemovePriceAddon(Owner);
            }
        }
    }
}