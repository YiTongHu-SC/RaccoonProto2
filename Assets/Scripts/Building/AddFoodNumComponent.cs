using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddFoodNumComponent : PawnComponent
    {
        public int Addon = 1;
        private Placeable PlaceOwner { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            PlaceOwner = (Placeable)Owner;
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

        public override void HandleInput()
        {
        }

        public override void Tick(float deltaTime)
        {
        }

        public override void FixedTick(float deltaTime)
        {
        }
    }
}