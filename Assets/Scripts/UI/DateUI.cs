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

        private void Update()
        {
            DayImage.fillAmount = GameData.Instance.GameManager.TimeProgress;
            DateText.text = $"第{GameData.Instance.GameManager.Date}天";
        }
    }
}