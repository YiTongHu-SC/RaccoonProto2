using System;
using System.Collections;
using DG.Tweening;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MaskUI : MonoBehaviour
    {
        [SerializeField] private Transform MaskT;
        [SerializeField] private float MaxSize;
        [SerializeField] private float MinSize;
        [SerializeField] private float Duration;
        [SerializeField] private float BlackDuration;
        [SerializeField] private bool IsStartOpen;
        private RectTransform _rectTransform;
        private bool IsActive { get; set; }

        private void Start()
        {
            MaskT.localScale = MaxSize * Vector3.one;
            _rectTransform = MaskT.GetComponent<RectTransform>();
            IsActive = true;
        }

        private void Update()
        {
            if (!IsActive) return;
            var width = Mathf.Max(Screen.width, Screen.height);
            _rectTransform.sizeDelta = new Vector2(width, width);
        }

        public void Open()
        {
            MaskT.DOScale(MinSize, Duration);
        }

        public void Close()
        {
            MaskT.DOScale(MaxSize, Duration);
        }

        private void OnTransition()
        {
            StartCoroutine(TransitionCoroutine());
        }

        private IEnumerator TransitionCoroutine()
        {
            Open();
            yield return new WaitForSeconds(Duration);
            yield return new WaitForSeconds(BlackDuration);
            Close();
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised += OnTransition;
            // GameEvent.Instance.OnPlayStartEvent.EventRaised += OnTransition;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised -= OnTransition;
            // GameEvent.Instance.OnPlayStartEvent.EventRaised -= OnTransition;
        }
    }
}