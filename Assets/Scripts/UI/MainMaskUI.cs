using System.Collections;
using DG.Tweening;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMaskUI : MonoBehaviour
    {
        [SerializeField] private Image MaskImage;
        [SerializeField] private float MaxSize;
        [SerializeField] private float MinSize;
        [SerializeField] private float Duration;
        [SerializeField] private float BlackDuration;
        private static readonly int Radius = Shader.PropertyToID("_Radius");
        private Material _material;
        private float _radius;

        private void Start()
        {
            _material = Instantiate(MaskImage.material);
            MaskImage.material = _material;
            SetRadius(MaxSize);
        }

        private void Update()
        {
            // if (!_isActive) return;
            // UpdateMaskSize();
        }

        // private void UpdateMaskSize()
        // {
        //     var width = Mathf.Max(Screen.width, Screen.height);
        //     _rectTransform.sizeDelta = new Vector2(width, width);
        // }

        public void Open()
        {
            SetRadius(MaxSize);
            DOTween.To(() => _radius, SetRadius, MinSize, Duration);
        }

        private void SetRadius(float value)
        {
            _radius = value;
            _material.SetFloat(Radius, value);
        }

        public void Close()
        {
            DOTween.To(() => _radius, SetRadius, MaxSize, Duration);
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
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised -= OnTransition;
        }
    }
}