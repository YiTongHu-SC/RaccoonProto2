using System;
using DG.Tweening;
using I2.Loc;
using Lean.Pool;
using TMPro;
using UnityEngine;

namespace UI
{
    public class TipUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private float TipDuration = 1;
        private Localize _localize;
        private RectTransform _rectTransform;
        private float _timer;

        private void Awake()
        {
            _localize = GetComponentInChildren<Localize>();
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
            _localize.Term = content;
            _rectTransform.DOAnchorPosY(_rectTransform.anchoredPosition.y + 50, 0.5f);
        }

        public void SetPos(Vector2 pos)
        {
            transform.position = pos;
        }
    }
}