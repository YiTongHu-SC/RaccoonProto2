using System.Collections.Generic;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class LandItemsUI : ItemControllerUI
    {
        protected override void AddItemIcons()
        {
            foreach (var itemID in GameData.Instance.ItemDataManager.LandIDs)
            {
                var itemIcon = GameData.Instance.SpawnLandIcon(Socket);
                itemIcon.SetItemData(itemID);
                itemIcon.SetGameUI(GameUI);
                itemIcon.SetOwner(this);
                ItemIcons.Add(itemIcon);
            }

            base.AddItemIcons();
        }
    }
}