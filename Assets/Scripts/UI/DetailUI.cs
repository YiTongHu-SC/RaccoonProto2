using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class DetailUI : MonoBehaviour, IPoolable
    {
        private IItemSetter _itemSetter;
        private RectTransform _rectTransform;
        private RectTransform _canvasRectTransform;
        public bool IsAlive { get; set; }

        private void Awake()
        {
            _itemSetter = GetComponent<IItemSetter>();
            _rectTransform = GetComponent<RectTransform>();
            _canvasRectTransform = GameData.Instance.GameUI.GetComponent<RectTransform>();
        }

        public void SetItem(ItemData itemData)
        {
            _itemSetter.SetItem(itemData);
        }

        public void OnSpawn()
        {
            IsAlive = true;
            UpdatePos();
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            UpdatePos();
        }

        private void UpdatePos()
        {
            // 跟随指针位置
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRectTransform, Input.mousePosition,
                GameData.Instance.UICamera, out var pos);
            _rectTransform.anchoredPosition = pos + GameConfig.Instance.DetailOffset;
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}