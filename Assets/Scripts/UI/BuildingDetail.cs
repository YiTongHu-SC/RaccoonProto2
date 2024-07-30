using System;
using Lean.Pool;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class BuildingDetail : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private TextMeshProUGUI ContentText;
        [SerializeField] private TextMeshProUGUI ScopeText;
        private RectTransform _rectTransform;
        private RectTransform _canvasRectTransform;
        public bool IsAlive { get; set; }

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _canvasRectTransform = GameData.Instance.GameUI.GetComponent<RectTransform>();
        }

        public void SetItem(ItemData itemData)
        {
            TitleText.text = itemData.Name;
            ContentText.text = itemData.Description;
            ScopeText.text = $"作用范围：{itemData.Scope}";
            UpdatePos();
        }

        public void OnSpawn()
        {
            IsAlive = true;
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