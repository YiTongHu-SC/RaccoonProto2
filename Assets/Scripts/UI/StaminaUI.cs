using System;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class StaminaUI : MonoBehaviour
    {
        [SerializeField] private Image ProgressImage;

        private void Update()
        {
            ProgressImage.fillAmount = GameData.Instance.StaminaProcess;
        }
    }
}