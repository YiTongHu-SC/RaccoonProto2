using Raccoon.Core;
using Raccoon.Singletons;

namespace UI
{
    public class ResItemsUI : ItemControllerUI
    {
        protected override void Start()
        {
            base.Start();
            ItemType = ItemType.Res;
        }

        protected override void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.ResIDs)
            {
                var itemIcon = GameData.Instance.SpawnResItemIcon(Socket);
                itemIcon.SetItemData(itemID);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                ItemIcons.Add(itemIcon);
            }

            base.AddItemIcons();
        }
    }
}