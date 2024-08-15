using System;
using UnityEngine;

namespace UI
{
    public class ConnectUI : MonoBehaviour
    {
        [SerializeField] private GameObject Content;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            IsOpen = false;
            Content.SetActive(IsOpen);
        }

        public void OnTriggerButton()
        {
            IsOpen = !IsOpen;
            Content.SetActive(IsOpen);
        }
    }
}