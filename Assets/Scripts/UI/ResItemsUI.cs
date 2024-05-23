using Raccoon.Singletons;

namespace UI
{
    public class ResItemsUI : ItemControllerUI
    {
        public int CurrentSelectItem { get; private set; }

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

            CurrentSelectItem = ItemIcons[0].GetItemID();
        }

        public void SellItem()
        {
            GameData.Instance.SellItem(CurrentSelectItem);
        }

        public void SelectItem(int itemID)
        {
            CurrentSelectItem = itemID;
            foreach (var icon in ItemIcons)
            {
                ((ResIcon)icon).SetSelectIcon(icon.GetItemID() == CurrentSelectItem);
            }
        }
    }
}