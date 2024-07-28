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
        [SerializeField] private TextMeshProUGUI DateText;
        [SerializeField] private Animator Animator;
        private static readonly int Bounce = Animator.StringToHash("Bounce");

        private void Update()
        {
            DayImage.fillAmount = 1 - GameData.Instance.GameManager.TimeProgress;
            DateText.text = $"第{GameData.Instance.GameManager.Date}天";
        }

        private void TriggerStart()
        {
            Animator.SetTrigger(Bounce);
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised += TriggerStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayStartEvent.EventRaised -= TriggerStart;
        }
    }
}