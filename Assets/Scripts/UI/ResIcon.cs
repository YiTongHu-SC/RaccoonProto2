using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ResIcon : ItemIcon
    {
        private ResData _itemData;
        private ResItemsUI Owner { get; set; }

        public override int GetItemID()
        {
            return _itemData.ItemID;
        }

        public override void SetItemData(int itemID)
        {
            base.SetItemData(itemID);
            _itemData = GameData.Instance.ItemDataManager.GetResData(itemID);
        }

        public void SetOwner(ResItemsUI resItemsUI)
        {
            Owner = resItemsUI;
        }

        public override void OnChooseItem()
        {
            base.OnChooseItem();
            Debug.Log("select Item");
            Owner.SelectItem(GetItemID());
        }

        public void SetSelectIcon(bool show)
        {
            IconImage.color = show ? Color.green : Color.white;
        }
    }
}