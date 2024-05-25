using Raccoon.Core;
using Raccoon.Singletons;

namespace UI
{
    public class ResIcon : ItemIcon
    {
        private ResData _itemData;

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetResData(itemID);
            WithBuilding = false;
            WithLand = false;
        }

        public override void OnChooseItem()
        {
            base.OnChooseItem();
            GameUI.SetCurrentItem(this);
        }
    }
}