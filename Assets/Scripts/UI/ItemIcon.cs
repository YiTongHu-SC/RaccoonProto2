using System;
using Lean.Pool;
using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        private Image _image;
        private TextMeshProUGUI _text;
        private int _num;
        private ItemData _itemData;

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void Init(ItemData itemData)
        {
            _itemData = itemData;
            _image.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
            ShowNum();
        }

        public void OnSpawn()
        {
            _num = 0;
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
            if (_num > 0)
            {
                _text.text = _num.ToString();
            }
            else
            {
                _text.text = string.Empty;
            }
        }

        public void OnPointerMove()
        {
            GameEvent.Instance.OnPointerMoveEvent.RaiseEvent();
        }

        public void OnPointerEnter()
        {
            GameData.Instance.CurrentPointerItem = _itemData;
            GameEvent.Instance.OnPointerEnterEvent.RaiseEvent();
        }

        public void OnPointerExit()
        {
            GameEvent.Instance.OnPointerExitEvent.RaiseEvent();
        }
    }
}