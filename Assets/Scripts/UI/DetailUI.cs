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
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRectTransform, Input.mousePosition,
                GameData.Instance.UICamera, out var pos);
            _rectTransform.anchoredPosition = pos;
        }

        /// <summary>
        /// 防止详情显示超出屏幕范围
        /// </summary>
        private void UpdatePivot()
        {
            if (Input.mousePosition.y < GameConfig.Instance.DetailPosLimit.y * Screen.height)
            {
                if (Input.mousePosition.x < GameConfig.Instance.DetailPosLimit.x * Screen.width)
                {
                    _rectTransform.pivot = new Vector2(-0.05f, -0.05f);
                }
                else
                {
                    _rectTransform.pivot = new Vector2(1.05f, -0.05f);
                }
            }
            else
            {
                if (Input.mousePosition.x < GameConfig.Instance.DetailPosLimit.x * Screen.width)
                {
                    _rectTransform.pivot = new Vector2(-0.05f, 1.05f);
                }
                else
                {
                    _rectTransform.pivot = new Vector2(1.05f, 1.05f);
                }
            }
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}