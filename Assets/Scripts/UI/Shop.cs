using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;

        public bool IsOpen { get; private set; }

        private void Start()
        {
            CloseShop();
        }

        private void OpenShop()
        {
            IsOpen = true;
            OpenPanel();
            GameData.Instance.GameUI.SetItemSlot(false);
        }

        public void CloseShop()
        {
            IsOpen = false;
            ClosePanel();
            GameData.Instance.GameUI.SetItemSlot(true);
        }

        private void OpenPanel()
        {
            IsOpen = true;
            ShopPanel.SetActive(true);
            ShopMask.SetActive(true);
        }

        private void ClosePanel()
        {
            IsOpen = false;
            ShopPanel.SetActive(false);
            ShopMask.SetActive(false);
        }

        public void ClickButton()
        {
            if (IsOpen)
            {
                CloseShop();
            }
            else
            {
                OpenShop();
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised += ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised += OnPlaceDone;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= OnPlaceDone;
        }

        private void ChooseCard()
        {
            if (!IsOpen) return;
            ClosePanel();
        }

        private void OnPlaceDone()
        {
            if (!IsOpen) return;
            OpenPanel();
        }
    }
}