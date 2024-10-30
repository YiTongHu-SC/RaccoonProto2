using Raccoon.Ability;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class EnableCropGrowComponent : PawnComponent
    {
        public override void OnPlace()
        {
            base.OnPlace();
            GameData.Instance.IsActiveCropGrowAbility = true;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.IsActiveCropGrowAbility = false;
        }
    }
}