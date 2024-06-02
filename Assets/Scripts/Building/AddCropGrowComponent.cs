using Raccoon.Ability;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddCropGrowComponent : PawnComponent
    {
        public float Multiplier = 1.5f;
        public Placeable PlaceOwner { get; private set; }

        public override void Init()
        {
            base.Init();
        }

        private void AddMultipliers()
        {
            foreach (var neighbour in GameData.Instance.BuildingDataManager.NeighbourVec)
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