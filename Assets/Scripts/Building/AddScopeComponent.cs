namespace Raccoon.Core
{
    public class AddScopeComponent : PlaceAbleComponent
    {
        public int Addon = 1;

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
            RefreshNeighbourBuildings();
        }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.AddScope(Owner, Addon);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveScopeAddon(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
            RefreshNeighbourBuildings();
        }

        private void RefreshNeighbourBuildings()
        {
            foreach (var cell in PlaceOwner.Neighbours)
            {
                if (cell == PlaceOwner.CurrentCell) continue;
                if (cell.CellHold.IsHolding && (cell.CellHold.CurrentPlaceable.ItemType == ItemType.Building))
                {
                    cell.CellHold.CurrentPlaceable.RefreshBuildingNeighbour();
                    cell.CellHold.CurrentPlaceable.RefreshComponent();
                }
            }
        }
    }
}