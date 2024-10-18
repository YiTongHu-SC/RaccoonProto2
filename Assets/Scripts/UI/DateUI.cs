using System;
using I2.Loc;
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
        [SerializeField] private LocalizationParamsManager DateParamsManager;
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
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised += OnNightStart;
            GameEvent.Instance.OnGameInit.EventRaised += OnGameInit;
        }

        private void OnGameInit()
        {
            IsOnDay = GameData.Instance.LevelDirector.IsOnDayTime;
            DayGo.SetActive(IsOnDay);
            NightGo.SetActive(!IsOnDay);
            if (IsOnDay)
            {
                DayAnimator.SetTrigger(Bounce);
            }
            else
            {
                NightAnimator.SetTrigger(Bounce);
            }

            DateParamsManager.SetParameterValue("Date",
                GameData.Instance.LevelDirector.Date.ToString(), true);
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
            GameEvent.Instance.NightStartEvent.EventRaised -= OnNightStart;
            GameEvent.Instance.OnGameInit.EventRaised -= OnGameInit;
        }

        private void OnDayStart()
        {
            IsOnDay = true;
            DayGo.SetActive(IsOnDay);
            NightGo.SetActive(!IsOnDay);
            DayAnimator.SetTrigger(Bounce);
            DateParamsManager.SetParameterValue("Date",
                GameData.Instance.LevelDirector.Date.ToString(), true);
        }

        private void OnNightStart()
        {
            IsOnDay = false;
            DayGo.SetActive(IsOnDay);
            NightGo.SetActive(!IsOnDay);
            NightAnimator.SetTrigger(Bounce);
        }
    }
}