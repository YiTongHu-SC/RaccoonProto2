using Raccoon.Core;
using Raccoon.Singletons;

namespace UI
{
    public class BuildingIcon : ItemIcon
    {
        private BuildingData _itemData;

        public override int GetItemID()
        {
            return _itemData.ItemID;
        }

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetBuildingData(itemID);
        }

        public override void OnChooseItem()
        {
            GameUI.BuildingActive(this);
        }
    }
}