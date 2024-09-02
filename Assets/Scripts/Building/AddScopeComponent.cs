using System.Collections.Generic;
using Raccoon.Grid;
using UnityEngine;

namespace Raccoon.Core
{
    public class AddScopeComponent : PlaceAbleComponent
    {
        public int Addon = 1;
        private List<HexCell> Neighbours { get; set; }
        private bool IsDead { get; set; }

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
            RefreshNeighbourBuildings(PlaceOwner.ItemData.Scope);
        }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            Neighbours = PlaceOwner.CurrentCell.GetNeighbours(PlaceOwner.ItemData.Scope);
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.AddScope(Owner, Addon);
            }

            Debug.Log("OnAddBuff");
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in Neighbours)
            {
                cell.PlaceableData.RemoveScopeAddon(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
            RefreshNeighbourBuildings(PlaceOwner.ItemData.Scope);
        }
    }
}