using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class Building : Placeable
    {
        public bool InitRandomAnimatorTimeStart = false;
        public string IdleAnimatorName = "BuildingIdle";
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
            if (InitRandomAnimatorTimeStart)
            {
                Debug.Log("PawnAnimator Play Random");
                PawnAnimator.Play(IdleAnimatorName, -1, Random.value);
            }

            RefreshBuildingNeighbour();
            base.OnPlacePawn();
        }
    }
}