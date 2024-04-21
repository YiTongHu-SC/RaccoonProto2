using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class ItemIcon : MonoBehaviour, IPoolable
    {
        private RectTransform _rectTransform;
        private Image _image;
        private TextMeshProUGUI _text;
        private int _num;
        private ItemData _itemData;
        private Vector3 _initPos;
        public ItemData ItemData => _itemData;

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(ItemData itemData)
        {
            _itemData = itemData;
            _image.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
            transform.localPosition = Vector3.zero;
            _initPos = transform.localPosition;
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

        public void SetPos(Vector2 mousePos)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, mousePos, Camera.main,
                out Vector3 pos);
            _rectTransform.position = pos;
        }

        public void ResetPos()
        {
            _rectTransform.localPosition = _initPos;
        }
    }
}