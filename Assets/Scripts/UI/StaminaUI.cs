using System;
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
        private float FadeTimer { get; set; }
        private bool IsOnDayStart { get; set; }

        private void Start()
        {
            var c = GameConfig.Instance.GreenColor;
            c.a = 0;
            ShowTipText.color = c;
            FadeTimer = 0;
            IsOnDayStart = false;
            _maxSliderVal = GameConfig.Instance.MaxStamina / GameConfig.Instance.ClickStamina;
            StaminaSlider.maxValue = _maxSliderVal;
            BarTopImage.uvRect = new Rect(0, 0, _maxSliderVal, 1);
        }

        private void Update()
        {
            StaminaSlider.value = GameData.Instance.CurrentStaminaCount;
            // ProgressImage.fillAmount = GameData.Instance.StaminaProcess;
            if (IsOnDayStart)
            {
                FadeTimer += Time.deltaTime;
                if (FadeTimer > Delay)
                {
                    ShowTipText.DOFade(0f, FadeDuration);
                    IsOnDayStart = false;
                }
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
        }

        private void OnDayStart()
        {
            IsOnDayStart = true;
            ShowTipText.color = GameConfig.Instance.GreenColor;
            var pos = ShowTipText.rectTransform.anchoredPosition;
            ShowTipText.rectTransform.DOJumpAnchorPos(pos + JumpVal * Vector2.up,
                JumpPower, 1, JumpDuration);
        }
    }
}