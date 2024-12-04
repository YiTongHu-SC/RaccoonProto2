
namespace Raccoon.Core
{
    public class AddFoodNumComponent : PlaceAbleComponent
    {
        public long Addon = 1;

        public override void OnPlace()
        {
            base.OnPlace();
            OnAddBuff();
        }

        protected override void OnAddBuff()
        {
            base.OnAddBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.AddFoodNumAddon(Owner, Addon);
            }
        }

        protected override void OnRemoveBuff()
        {
            base.OnRemoveBuff();
            foreach (var cell in PlaceOwner.Neighbours)
            {
                cell.PlaceableData.RemoveFoodNumAddon(Owner);
            }
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            OnRemoveBuff();
        }
    }
}