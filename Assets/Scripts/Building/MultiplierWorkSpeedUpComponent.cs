using Raccoon.Ability;

namespace Raccoon.Core
{
    public class MultiplierWorkSpeedUpComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;

        private void AddMultipliers()
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in neighbours)
            {
                cell.PlaceableData.AddWorkSpeedUpMultipliers(Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            AddMultipliers();
        }
    }
}