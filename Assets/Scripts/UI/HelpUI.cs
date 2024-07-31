using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class HelpUI : MonoBehaviour
    {
        [SerializeField] private GameObject Mask;
        [SerializeField] private GameObject Content;
        private bool IsOpen { get; set; }

        private void Start()
        {
            SetHelpEnable(false);
        }

        public void TriggerButton()
        {
            SetHelpEnable(!IsOpen);
        }

        private void SetHelpEnable(bool enable)
        {
            IsOpen = enable;
            Mask.SetActive(enable);
            Content.SetActive(enable);
            GameData.Instance.GameManager.SetPauseGame(enable);
        }
    }
}