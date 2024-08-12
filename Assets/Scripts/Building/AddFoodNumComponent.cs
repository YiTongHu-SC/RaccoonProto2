using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddFoodNumComponent : PlaceAbleComponent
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
                cell.PlaceableData.AddFoodNumAddon(Addon);
            }
        }
    }
}