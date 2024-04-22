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
        public ItemSlotUI CurrentSlot { get; set; }

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(ItemSlot slotData, ItemSlotUI slot)
        {
            _itemData = slotData.HoldItem;
            _num = slotData.Num;
            _image.sprite = GameData.Instance.GetItemSprite(_itemData.ItemID);
            SetSlot(slot);
            ResetPosition();
            ShowNum();
        }

        public void SetSlot(ItemSlotUI slot)
        {
            CurrentSlot = slot;
            _slotSocket = slot.Socket;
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
            _text.text = _num > 1 ? _num.ToString() : string.Empty;
        }

        public void SetPos(Vector2 mousePos)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, mousePos, Camera.main,
                out Vector3 pos);
            _rectTransform.position = pos;
        }

        public void ResetPosition()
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