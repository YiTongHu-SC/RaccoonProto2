using Raccoon.Singletons;
using UI;
using UnityEngine;

namespace Raccoon.Core
{
    public class CardBuilding : CardComponent
    {
        public override void OnPurchase()
        {
            GameData.Instance.GameUI.PlaceItem(Owner.CardData, PlaceMode.Once, 0);
            GameEvent.Instance.ChooseCardEvent.RaiseEvent();
            // Owner.KillSelf();
        }
    }
}