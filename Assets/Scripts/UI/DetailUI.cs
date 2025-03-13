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

        public void SetDetail(string title, string content)
        {
            _itemSetter.SetInfo(title, content);
        }

        public void OnSpawn()
        {
            IsAlive = true;
            UpdatePivot();
            UpdatePos();
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void Update()
        {
            UpdatePivot();
            UpdatePos();
        }

        private void UpdatePos()
        {
            // 跟随指针位置
        }

        /// <summary>
        /// 防止详情显示超出屏幕范围
        /// </summary>
        private void UpdatePivot()
        {
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}