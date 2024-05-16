using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Image;
        [SerializeField] private TextMeshProUGUI Text;
        private ItemData _itemData;
        private int _itemNum;
        public int ItemID => _itemData.ItemID;

        public void SetItemData(int itemID)
        {
            _itemData = GameData.Instance.ItemDataManager.GetData(itemID);
            Image.sprite = GameData.Instance.ItemDataManager.GetSprite(itemID);
        }

        public void SetItemNum(int num)
        {
            _itemNum = num;
            Text.text = num.ToString();
        }

        public void OnSpawn()
        {
            SetItemNum(0);
        }

        public void OnDespawn()
        {
        }
    }
}