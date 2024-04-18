using System;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private Image ShowImage;

        private void OnEnable()
        {
            GameEvent.Instance.UpdateHealthEvent.EventRaised += OnUpdateHealth;
        }

        private void OnDisable()
        {
            GameEvent.Instance.UpdateHealthEvent.EventRaised -= OnUpdateHealth;
        }

        private void OnUpdateHealth(float val)
        {
            ShowImage.fillAmount = val;
        }
    }
}