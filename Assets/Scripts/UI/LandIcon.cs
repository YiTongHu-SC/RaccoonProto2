using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class LandIcon : ItemIcon
    {
        private LandData _itemData;

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetLandData(itemID);
            WithBuilding = false;
            WithLand = true;
        }

        public override void OnChooseItem()
        {
            base.OnChooseItem();
            GameUI.SetCurrentItem(this);
        }
    }
}