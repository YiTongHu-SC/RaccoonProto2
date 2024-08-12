using Raccoon.Ability;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class MultiplierMoveSpeedUpComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;

        private void AddMultipliers()
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in neighbours)
            {
                cell.PlaceableData.AddMoveSpeedUpMultipliers(Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }
        
    }
}