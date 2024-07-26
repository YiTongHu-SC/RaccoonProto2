using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class MultiplierCropGrowComponent : PawnComponent
    {
        public float Multiplier = 1.5f;
        private Placeable PlaceOwner { get; set; }

        private void AddMultipliers()
        {
            foreach (var neighbour in GameData.Instance.NeighbourVec)
            {
                var cell = GameData.Instance.BuildingDataManager.GetNeighbourCell(PlaceOwner.CurrentCell, neighbour);
                cell.PlaceableData.AddGrowSpeedMultipliers(Multiplier);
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