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
        [SerializeField] private float Delay = 1f;
        [SerializeField] private float JumpPower = 1f;
        [SerializeField] private float JumpVal = 1f;
        [SerializeField] private float JumpDuration = 1f;
        private int _maxSliderVal;
        private Color _tipColor;

        private void Start()
        {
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
            StartCoroutine(ShowTipCoroutine());
        }

        IEnumerator ShowTipCoroutine()
        {
            var pos = ShowTipText.rectTransform.anchoredPosition;
            ShowTipText.color = _tipColor;
            ShowTipText.rectTransform.DOJumpAnchorPos(pos + JumpVal * Vector2.up,
                JumpPower, 1, JumpDuration);
            yield return new WaitForSeconds(Delay);
            ShowTipText.DOFade(0f, FadeDuration);
        }
    }
}