using Raccoon.Singletons;

namespace Raccoon.Core
{
    public class CardPack : CardComponent
    {
        public override void OnPurchase()
        {
            if (GameData.Instance.TryCostCoins(Owner.ItemData.Value))
            {
                // TODO: 购买卡包
                Owner.KillSelf();
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
            }
        }
    }
}