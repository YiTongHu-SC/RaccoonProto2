using System;
using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class CardPack : CardComponent
    {
        public override void OnPurchase()
        {
            if (GameData.Instance.TryCostCoins(Convert.ToUInt64(Owner.ItemData.Value)))
            {
                GameEvent.Instance.OnPurchaseCardPack.RaiseEvent();
                GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
                Owner.KillSelf();
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_InsufficientCoins");
                GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
            }
        }
    }
}