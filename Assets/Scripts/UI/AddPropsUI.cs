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
        [SerializeField] private float UIOffset = 100;
        [SerializeField] private float JumpDistance1 = 20;
        [SerializeField] private float JumpDistance2 = 20;
        [SerializeField] private float JumpDuration1 = 0.2f;
        [SerializeField] private float JumpDuration2 = 0.2f;
        [SerializeField] private float ScaleSize = 1.5f;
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
            _rectTransform.localScale = Vector3.one;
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

        public virtual void SetItem(int itemId, float num)
        {
        }

        public void SetPos(Vector3 pos)
        {
            // transform.position = pos + WorldOffset * Vector3.up;
            transform.position = pos;
            _rectTransform.anchoredPosition += UIOffset * Vector2.up;
            _rectTransform.DOAnchorPosY(_rectTransform.anchoredPosition.y + JumpDistance1, JumpDuration1);
            _rectTransform.DOScale(ScaleSize * Vector3.one, JumpDuration1);
            StartCoroutine(JumpFadeCoroutine());
        }

        IEnumerator JumpFadeCoroutine()
        {
            IconImage.color = Color.white;
            Content.color = Color.black;
            yield return new WaitForSeconds(JumpDuration1);
            IconImage.DOFade(0, JumpDuration2);
            Content.DOFade(0, JumpDuration2);
            _rectTransform.DOAnchorPosY(_rectTransform.anchoredPosition.y + JumpDistance2, JumpDuration2);
            _rectTransform.DOScale(Vector3.one, JumpDuration2);
        }
    }
}