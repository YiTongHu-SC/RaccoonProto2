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
        private Image _image;
        private TextMeshProUGUI _text;
        private RectTransform _rectTransform;
        private SlotUI SlotUI { get; set; }
        private SlotData SlotData { get; set; }
        public ItemData ItemData => SlotData.ItemData;
        public int ItemNum => SlotData.ItemNum;
        public int ItemID => ItemData.ItemID;
        public int SlotId => SlotUI.SlotID;

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(SlotData slotData, SlotUI slotUI)
        {
            SlotData = slotData;
            SlotUI = slotUI;
            _image.sprite = GameData.Instance.GetItemSprite(ItemID);
            ResetPosition();
            ShowNum();
        }

        public void ResetData(SlotData slotData)
        {
            SlotData = slotData;
            _image.sprite = GameData.Instance.GetItemSprite(ItemID);
            ShowNum();
        }

        public void ResetUI(SlotUI slotUI)
        {
            SlotUI = slotUI;
            ResetPosition();
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }

        private void ShowNum()
        {
            _text.text = ItemNum > 1 ? ItemNum.ToString() : string.Empty;
        }

        public void SetPos(Vector2 mousePos)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(_rectTransform, mousePos, Camera.main,
                out Vector3 pos);
            _rectTransform.position = pos;
        }

        public void ResetPosition()
        {
            _rectTransform.position = SlotUI.Socket.position;
            _rectTransform.localScale = Vector3.one;
        }

        public void SetHold()
        {
            _rectTransform.SetAsLastSibling();
            _rectTransform.localScale = GameConfig.Instance.HoldScale * Vector3.one;
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }
    }
}