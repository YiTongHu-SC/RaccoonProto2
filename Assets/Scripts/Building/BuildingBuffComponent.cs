using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingBuffComponent : PlaceAbleComponent
    {
        public float Multiplier = 1f;

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }

        private void AddMultipliers()
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in neighbours)
            {
                cell.PlaceableData.AddBuildingBuffMultiplier(Multiplier);
            }
        }
    }
}