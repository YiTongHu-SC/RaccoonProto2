using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        [SerializeField] private Image Image;
        private ItemData _itemData;

        public void SetItemData(int itemID)
        {
            _itemData = GameData.Instance.ItemDataManager.GetData(itemID);
            Image.sprite = GameData.Instance.ItemDataManager.GetSprite(itemID);
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}