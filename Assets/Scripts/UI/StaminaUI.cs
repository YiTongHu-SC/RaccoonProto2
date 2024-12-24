using System;
using System.Collections;
using DG.Tweening;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class StaminaUI : MonoBehaviour
    {
        [SerializeField] private RawImage BarTopImage;
        [SerializeField] private Slider StaminaSlider;
        [SerializeField] private TextMeshProUGUI ShowTipText;
        [SerializeField] private float FadeDuration = 2f;
        [SerializeField] private float JumpPower = 1f;
        [SerializeField] private float JumpVal = 1f;
        [SerializeField] private float JumpDuration = 1f;
        private bool _isStaminaFull;
        private int _maxSliderVal;
        private Color _tipColor;
        private Vector2 _staminaPos;

        private void Start()
        {
            _isStaminaFull = false;
            _staminaPos = ShowTipText.rectTransform.anchoredPosition;
            _tipColor = ShowTipText.color;
            var c = _tipColor;
            c.a = 0;
            ShowTipText.color = c;
            _maxSliderVal = GameConfig.Instance.MaxStamina / GameConfig.Instance.ClickStamina;
            StaminaSlider.maxValue = _maxSliderVal;
            BarTopImage.uvRect = new Rect(0, 0, _maxSliderVal, 1);
        }

        private void Update()
        {
            StaminaSlider.value = GameData.Instance.CurrentStaminaCount;
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnStaminaFull.EventRaised += OnStaminaFull;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnStaminaFull.EventRaised -= OnStaminaFull;
        }

        private void OnStaminaFull()
        {
            // if (_isStaminaFull) return;
            StartCoroutine(ShowTipCoroutine());
        }

        IEnumerator ShowTipCoroutine()
        {
            _isStaminaFull = true;
            ShowTipText.color = _tipColor;
            ShowTipText.rectTransform.DOJumpAnchorPos(_staminaPos + JumpVal * Vector2.up,
                JumpPower, 1, JumpDuration);
            yield return new WaitForSeconds(FadeDuration);
            ShowTipText.DOFade(0f, FadeDuration);
            _isStaminaFull = false;
        }
    }
}