using System;
using Lean.Pool;
using Raccoon;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        private Image _image;

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        public void Init(ItemData itemData)
        {
            _image.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}