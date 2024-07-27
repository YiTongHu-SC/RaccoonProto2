using System;
using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

namespace UI
{
    public class TipUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private float TipDuration = 1;
        private TextMeshProUGUI _textMeshProUGUI;
        private RectTransform _rectTransform;
        private float _timer;

        private void Awake()
        {
            _textMeshProUGUI = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnSpawn()
        {
            _timer = 0;
        }

        public void OnDespawn()
        {
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer > TipDuration)
            {
                LeanPool.Despawn(this);
            }
        }

        public void SetContent(string content)
        {
            _textMeshProUGUI.text = content;
            _rectTransform.DOAnchorPosY(_rectTransform.anchoredPosition.y + 50, 0.5f);
        }

        public void SetPos(Vector2 pos)
        {
            transform.position = pos;
        }
    }
}