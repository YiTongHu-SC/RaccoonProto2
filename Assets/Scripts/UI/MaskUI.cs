using System;
using DG.Tweening;
using UnityEngine;

namespace UI
{
    public class MaskUI : MonoBehaviour
    {
        [SerializeField] private Transform MaskT;
        [SerializeField] private float MaxSize;
        [SerializeField] private float MinSize;
        [SerializeField] private float Duration;
        [SerializeField] private bool IsStartOpen;
        private RectTransform _rectTransform;

        private void Start()
        {
            MaskT.localScale = (IsStartOpen ? MinSize : MaxSize) * Vector3.one;
            _rectTransform = MaskT.GetComponent<RectTransform>();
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
    }
}