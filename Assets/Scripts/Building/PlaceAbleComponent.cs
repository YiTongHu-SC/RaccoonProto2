using Raccoon.Ability;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlaceAbleComponent : PawnComponent
    {
        protected Placeable PlaceOwner { get; private set; }

        public override void SetOwner(Pawn pawn)
        {
            base.SetOwner(pawn);
            PlaceOwner = (Placeable)Owner;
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

        protected void RefreshNeighbourBuildings(int range, bool ignoreSelf = true)
        {
            var neighbours = PlaceOwner.CurrentCell.GetNeighbours(range);
            foreach (var cell in neighbours)
            {
                if (ignoreSelf && cell == PlaceOwner.CurrentCell) continue;
                if (cell.CellHold.IsHolding && (cell.CellHold.CurrentPlaceable.ItemType == ItemType.Building))
                {
                    cell.CellHold.CurrentPlaceable.RefreshComponent();
                }
            }
        }

        public override void OnRefresh()
        {
            base.OnRefresh();
            OnDespawn();
            OnPlace();
        }
    }
}