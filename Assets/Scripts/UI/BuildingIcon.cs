using Raccoon.Core;
using Raccoon.Singletons;

namespace UI
{
    public class BuildingIcon : ItemIcon
    {
        private BuildingData _itemData;

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetBuildingData(itemID);
            WithBuilding = true;
            WithLand = true;
        }

        public override void OnChooseItem()
        {
            base.OnChooseItem();
            GameUI.SetCurrentItem(this);
        }
    }
}