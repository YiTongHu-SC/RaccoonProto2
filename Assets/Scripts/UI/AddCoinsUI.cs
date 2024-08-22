using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

namespace UI
{
    public class AddCoinsUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private float TipDuration = 1;
        [SerializeField] private float Offset = 0.2f;
        [SerializeField] private float RectOffset = 100;
        [SerializeField] private float Jump = 20;
        private TextMeshProUGUI _coinsText;
        private RectTransform _rectTransform;
        private float _timer;

        private void Awake()
        {
            _coinsText = GetComponentInChildren<TextMeshProUGUI>();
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

        public void SetCoins(int num)
        {
            _coinsText.text = $"+{num}";
        }

        public void SetPos(Vector3 pos)
        {
            transform.position = pos + Offset * Vector3.up;
            _rectTransform.anchoredPosition += RectOffset * Vector2.up;
            _rectTransform.DOAnchorPosY(_rectTransform.anchoredPosition.y + Jump, 0.2f);
        }
    }
}