using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameTest
{
    public class TestDoTweenColor : MonoBehaviour
    {
        public Color Color0;
        public Color Color1;
        private SpriteRenderer _spriteRenderer;
        private TweenerCore<Color, Color, ColorOptions> _dotweenTask;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            _spriteRenderer.color = Color0;
        }

        private void OnDisable()
        {
            DOTween.Kill(_spriteRenderer);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                _spriteRenderer.DOColor(Color1, 5);
            }

            if (Input.GetKeyDown(KeyCode.J))
            {
                _spriteRenderer.color = Color0;
            }
        }
    }
}