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
        private int _num;

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        public void Init(ItemData itemData)
        {
            _image.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
            ShowNum();
        }

        public void OnSpawn()
        {
            _num = -1;
        }

        public void OnDespawn()
        {
        }

        public void SetNum(int n)
        {
            _num = n;
            ShowNum();
        }

        private void ShowNum()
        {
        }
    }
}