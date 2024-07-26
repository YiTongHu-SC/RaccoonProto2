using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CardBuilding : CardComponent
    {
        public override void OnPurchase()
        {
            GameData.Instance.GameCardRecord.UpdateCardNum(Owner.ItemID);
            GameData.Instance.GameUI.SetPlaceItem(Owner.CardData);
            GameEvent.Instance.ChooseCardEvent.RaiseEvent();
            Owner.KillSelf();
        }
    }
}