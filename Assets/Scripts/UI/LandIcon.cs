using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class LandIcon : ItemIcon
    {
        private LandData _itemData;

        public override int GetItemID()
        {
            return _itemData.ItemID;
        }

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetLandData(itemID);
        }

        public override void OnChooseItem()
        {
            base.OnChooseItem();
            Debug.Log("LandIcon OnChoose");
        }
    }
}