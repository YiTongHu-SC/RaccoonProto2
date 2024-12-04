using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class ClickBirdDropCoinsComponent : PlaceAbleComponent
    {
        public override void OnPlace()
        {
            base.OnPlace();
            GameData.Instance.IsActiveBirdClickBuff = true;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            GameData.Instance.IsActiveBirdClickBuff = false;
        }
    }
}