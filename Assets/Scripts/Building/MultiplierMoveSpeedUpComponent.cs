namespace Raccoon.Core
{
    public class MultiplierMoveSpeedUpComponent : PlaceAbleComponent
    {
        public float Multiplier = 0.5f;

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.AddMoveSpeedUpMultipliers(Owner, Multiplier);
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
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveMoveSpeedUpMultipliers(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}