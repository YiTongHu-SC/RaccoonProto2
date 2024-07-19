using System;
using UnityEngine;

namespace UI
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private GameObject ShopPanel;

        public bool IsOpen { get; private set; }

        private void Start()
        {
            Close();
        }

        public void Open()
        {
            IsOpen = true;
            ShopPanel.SetActive(true);
        }

        public void Close()
        {
            IsOpen = false;
            ShopPanel.SetActive(false);
        }

        public void ClickButton()
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }
}