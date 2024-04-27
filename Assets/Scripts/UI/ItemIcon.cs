using System;
using System.Collections;
using DG.Tweening;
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
        private RectTransform _rectTransform;
        private ItemData _itemData;
        private SlotUI SlotUI { get; set; }
        private SlotData SlotData { get; set; }
        public ItemData ItemData => _itemData;
        public int ItemNum => SlotData.ItemNum;
        public int ItemID => ItemData.ItemID;
        public int SlotId => SlotUI.SlotID;
        private bool _onSlot;

        delegate void CallBack();

        private void Awake()
        {
            _image = GetComponent<Image>();
            _text = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Init(SlotData slotData, SlotUI slotUI)
        {
            _onSlot = true;
            SlotData = slotData;
            SlotUI = slotUI;
            _itemData = slotData.ItemData;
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

        private void SetIconByData(ItemData itemData)
        {
            _itemData = itemData;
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
            _onSlot = false;
        }

        public void OnDespawn()
        {
        }

        private void ShowNum()
        {
            if (_onSlot)
            {
                _text.text = ItemNum > 1 ? ItemNum.ToString() : string.Empty;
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

        public void OnUseClick()
        {
            var item = GameData.Instance.SpawnItemIcon();
            item.SetIconByData(ItemData);
            var heroPos = GameData.Instance.Hero.Position;
            var heroScreenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, heroPos);
            item.SetPos(heroScreenPos);
            item.OnUse();
        }

        private void OnUse()
        {
            var target = _rectTransform.position.y + 1;
            _rectTransform.localScale = GameConfig.Instance.HoldScale * Vector3.one;
            _rectTransform.DOMoveY(target, 0.5f);
            StartCoroutine(DoDelay(DoOnUse, 0.5f));
        }

        IEnumerator DoDelay(CallBack callBack, float delay)
        {
            yield return new WaitForSeconds(delay);
            callBack();
        }

        private void DoOnUse()
        {
            Debug.Log("DoOnUse");
            foreach (var buffData in GameData.Instance.BuffDict[ItemData.ItemID])
            {
                GameData.Instance.Hero.BuffObject.AddBuff(buffData);
            }

            DespawnSelf();
        }
    }
}