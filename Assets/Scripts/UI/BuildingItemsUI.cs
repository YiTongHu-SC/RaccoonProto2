using Raccoon.Core;
using Raccoon.Singletons;

namespace UI
{
    public class BuildingItemsUI : ItemControllerUI
    {
        protected override void Start()
        {
            base.Start();
            ItemType = ItemType.Building;
        }

        protected override void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                var itemIcon = GameData.Instance.SpawnBuildingItemIcon(Socket);
                itemIcon.SetItemData(itemID);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                ItemIcons.Add(itemIcon);
            }

            base.AddItemIcons();
        }
    }
}