using System.Collections.Generic;
using Raccoon.Ability;
using Raccoon.Grid;

namespace Raccoon.Core
{
    public class MultiplierWorkSpeedUpComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;
        private List<HexCell> Neighbours { get; set; }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            int addScope = PlaceOwner.ItemData.CanAddScope ? PlaceOwner.CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope + addScope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddWorkSpeedUpMultipliers(Owner, Multiplier);
            }
        }

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveWorkSpeedUpMultipliers(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}