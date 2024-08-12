using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddCropValComponent : PlaceAbleComponent
    {
        public int Addon = 1;

        public override void OnPlace()
        {
            base.OnPlace();
            AddAddons();
        }

        private void AddAddons()
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in neighbours)
            {
                cell.PlaceableData.AddPriceAddon(Addon);
            }
        }
    }
}