using UnityEngine;

namespace Raccoon.Core
{
    public class RainVfx : PlaceVFX
    {
        [HideInInspector] public int RainRate;

        protected override void Init()
        {
            base.Init();
            IsLoop = true;
            SetSpawnRate(RainRate);
        }

        public void SetSpawnRate(int rate)
        {
            RainRate = rate;
            VisualEffect.SetInt("RainRate", rate);
        }
    }
}