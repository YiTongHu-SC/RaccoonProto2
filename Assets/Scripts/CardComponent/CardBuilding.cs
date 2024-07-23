using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CardBuilding : CardComponent
    {
        public override void OnPurchase()
        {
            if (GameData.Instance.TryCostCoins(Owner.ItemData.Value))
            {
                GameData.Instance.GameUI.SetPlaceItem(Owner.CardData);
                GameEvent.Instance.ChooseCardEvent.RaiseEvent();
                Owner.KillSelf();
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
            }
        }
    }
}