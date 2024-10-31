using Raccoon.Ability;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class EnableRainBuffCropGrowComponent : PawnComponent
    {
        public override void OnPlace()
        {
            base.OnPlace();
            GameData.Instance.IsActiveRainBuffCropGrowAbility = true;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.IsActiveRainBuffCropGrowAbility = false;
        }
    }
}