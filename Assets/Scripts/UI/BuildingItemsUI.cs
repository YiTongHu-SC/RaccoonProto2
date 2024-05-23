using Raccoon.Singletons;

namespace UI
{
    public class BuildingItemsUI : ItemControllerUI
    {
        protected override void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.BuildingIDs)
            {
                var item = GameData.Instance.SpawnBuildingItemIcon(Socket);
                item.SetItemData(itemID);
                item.SetGameUI(GameUI);
                ItemIcons.Add(item);
            }
        }
    }
}