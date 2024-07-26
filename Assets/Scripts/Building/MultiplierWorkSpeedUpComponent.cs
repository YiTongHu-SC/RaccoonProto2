using Raccoon.Ability;

namespace Raccoon.Core
{
    public class MultiplierWorkSpeedUpComponent : PawnComponent
    {
        public float Multiplier = 0.5f;
        private Placeable PlaceOwner { get; set; }

        private void AddMultipliers()
        {
            foreach (var cell in PlaceOwner.CurrentCell.Neighbours)
            {
                cell.PlaceableData.AddWorkSpeedUpMultipliers(Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            PlaceOwner = (Placeable)Owner;
            AddMultipliers();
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