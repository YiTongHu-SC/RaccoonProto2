using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class DateUI : MonoBehaviour
    {
        [SerializeField] private Image DayImage;
        [SerializeField] private Image NightImage;
        [SerializeField] private GameObject DayGo;
        [SerializeField] private GameObject NightGo;
        [SerializeField] private TextMeshProUGUI DateText;
        [SerializeField] private Animator DayAnimator;
        [SerializeField] private Animator NightAnimator;
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        private bool IsOnDay { get; set; }

        private void Update()
        {
            if (IsOnDay)
            {
                DayImage.fillAmount = 1 - GameData.Instance.LevelDirector.DayTimeProgress;
            }
            else
            {
                NightImage.fillAmount = 1 - GameData.Instance.LevelDirector.NightTimeProgress;
            }

            DateText.text = $"第{GameData.Instance.LevelDirector.Date}天";
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised += OnNightStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised -= OnNightStart;
        }

        private void OnDayStart()
        {
            IsOnDay = true;
            DayGo.SetActive(true);
            NightGo.SetActive(false);
            DayAnimator.SetTrigger(Bounce);
        }

        private void OnNightStart()
        {
            IsOnDay = false;
            DayGo.SetActive(false);
            NightGo.SetActive(true);
            NightAnimator.SetTrigger(Bounce);
        }
    }
}