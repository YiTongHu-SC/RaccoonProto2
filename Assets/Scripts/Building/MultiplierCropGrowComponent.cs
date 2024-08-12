using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class MultiplierCropGrowComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;

        private void AddMultipliers()
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in neighbours)
            {
                cell.PlaceableData.AddGrowSpeedMultipliers(Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }
        
    }
}