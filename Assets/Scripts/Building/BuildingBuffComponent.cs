using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingBuffComponent : PawnComponent
    {
        public float Multiplier = 1f;
        private Placeable PlaceOwner { get; set; }

        public override void SetOwner(Pawn pawn)
        {
            base.SetOwner(pawn);
            PlaceOwner = (Placeable)Owner;
        }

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