using System;
using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class ConnectUI : MonoBehaviour
    {
        [SerializeField] private GameObject Content;
        private IGameUISocket _mainGameUI;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _mainGameUI = GetComponentInParent<MainGameUI>();
            IsOpen = false;
            Content.SetActive(IsOpen);
        }

        public void OnTriggerButton()
        {
            IsOpen = !IsOpen;
            Content.SetActive(IsOpen);
            _mainGameUI.SetSocketEnable(!IsOpen);
        }
    }
}