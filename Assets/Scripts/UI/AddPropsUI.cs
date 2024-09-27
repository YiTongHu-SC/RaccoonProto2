using System.Collections;
using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class AddPropsUI : MonoBehaviour, IPoolable
    {
        [SerializeField] private float TipDuration = 1;
        [SerializeField] private float WorldOffset = 0.2f;
        [SerializeField] private float UIOffset = 100;
        [SerializeField] private float JumpDistance = 20;
        [SerializeField] private float JumpPower = 20;
        [SerializeField] private float JumpDuration = 0.2f;
        protected Image IconImage;
        protected TextMeshProUGUI Content;
        private RectTransform _rectTransform;
        private float _timer;

        protected virtual void Awake()
        {
            IconImage = GetComponentInChildren<Image>();
            Content = GetComponentInChildren<TextMeshProUGUI>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnSpawn()
        {
            _timer = 0;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer > TipDuration)
            {
                LeanPool.Despawn(this);
            }
        }

        public void OnDespawn()
        {
        }

        public virtual void SetItem(int itemId, int num)
        {
        }

        public void SetPos(Vector3 pos)
        {
            transform.position = pos + WorldOffset * Vector3.up;
            _rectTransform.anchoredPosition += UIOffset * Vector2.up;
            _rectTransform.DOJumpAnchorPos(_rectTransform.anchoredPosition + JumpDistance * Vector2.up,
                JumpPower
                , 1,
                JumpDuration);
            StartCoroutine(JumpCoroutine());
        }

        IEnumerator JumpCoroutine()
        {
            IconImage.color = Color.white;
            Content.color = Color.black;
            yield return new WaitForSeconds(0.5f * TipDuration);
            IconImage.DOFade(0, 0.5f * TipDuration);
            Content.DOFade(0, 0.5f * TipDuration);
        }
    }
}