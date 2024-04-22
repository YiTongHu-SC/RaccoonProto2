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
        private RectTransform _slotSocket;
        public ItemData ItemData => _itemData;
        public int CurrentSlotId { get; set; }

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(ItemData itemData, ItemSlotUI slot)
        {
            CurrentSlotId = slot.SlotID;
            _itemData = itemData;
            _image.sprite = GameData.Instance.GetItemSprite(itemData.ItemID);
            _slotSocket = slot.Socket;
            ResetHold();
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

        public void ResetHold()
        {
            _rectTransform.position = _slotSocket.position;
            _rectTransform.localScale = Vector3.one;
        }

        public void SetHold()
        {
            _rectTransform.SetAsLastSibling();
            _rectTransform.localScale = GameConfig.Instance.HoldScale * Vector3.one;
        }
    }
}