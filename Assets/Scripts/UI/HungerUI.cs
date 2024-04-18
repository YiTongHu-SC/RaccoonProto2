using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HungerUI : MonoBehaviour
    {
        [SerializeField] private Image ShowImage;

        private void OnEnable()
        {
            GameEvent.Instance.UpdateHungerEvent.EventRaised += OnUpdateHunger;
        }

        private void OnDisable()
        {
            GameEvent.Instance.UpdateHungerEvent.EventRaised -= OnUpdateHunger;
        }

        private void OnUpdateHunger(float val)
        {
            ShowImage.fillAmount = val;
        }
    }
}