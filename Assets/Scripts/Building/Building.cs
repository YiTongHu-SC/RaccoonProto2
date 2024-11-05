using System.Collections.Generic;
using Raccoon.Grid;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class Building : Placeable
    {
        private IBuildingSetter _buildingSetter;

        protected override void Awake()
        {
            base.Awake();
            TryGetComponent(out _buildingSetter);
        }

        public override void SetItemData(int itemId)
        {
            base.SetItemData(itemId);
            _buildingSetter?.SetBuilding(itemId);
            GameData.Instance.GameCardRecord.AddBuilding(itemId);
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.GameCardRecord.RemoveBuilding(ItemData.ItemID);
            GameData.Instance.GameUI.RefreshSlotsPrice();
        }

        public override void OnPlacePawn()
        {
            RefreshBuildingNeighbour();
            base.OnPlacePawn();
        }
    }
}