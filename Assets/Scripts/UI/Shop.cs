using System;
using System.Collections.Generic;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class Shop : MonoBehaviour
    {
        [SerializeField] private List<Transform> CardSockets;
        [SerializeField] private List<CoinsCostUI> CoinsCosts;
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;
        [SerializeField] private Button RefreshButton;
        [SerializeField] private TextMeshProUGUI RefreshText;
        private bool IsOpen { get; set; }
        private List<int> CardIDs { get; set; }
        private List<CardUI> CurrentCards { get; set; }

        private void Awake()
        {
            CardIDs = new List<int>();
            CurrentCards = new List<CardUI>();
            GameData.Instance.RegisterShop(this);
        }

        private void Start()
        {
            OpenShop();
            RefreshShop();
            CloseShop();
        }

        private void ResetCards()
        {
            foreach (var card in CurrentCards)
            {
                card.KillSelf();
            }

            CardIDs.Clear();
            CurrentCards.Clear();
        }

        private void OpenShop()
        {
            IsOpen = true;
            OpenPanel();
            GameData.Instance.GameUI.SetItemSlot(false);
            GameData.Instance.TaskManager.SetCompleteEnable(!IsOpen);
            GameData.Instance.GameManager.SetPauseGame(true);
        }

        public void CloseShop()
        {
            IsOpen = false;
            ClosePanel();
            GameData.Instance.GameUI.SetItemSlot(true);
            GameData.Instance.TaskManager.SetCompleteEnable(!IsOpen);
            GameData.Instance.GameManager.SetPauseGame(false);
        }

        private void OpenPanel()
        {
            ShopPanel.SetActive(true);
            ShopMask.SetActive(true);
        }

        private void ClosePanel()
        {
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
            Debug.Log("OnPlaceDone");
            if (!IsOpen) return;
            OpenPanel();
        }

        public void TryRefreshShop()
        {
            if (GameData.Instance.TryCostCoins(GameConfig.Instance.CoinsRefresh))
            {
                RefreshShop();
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
            }
        }

        private void RefreshShop()
        {
            ResetCards();
            while (CardIDs.Count < CardSockets.Count)
            {
                int cardID = GameData.Instance.ItemDataManager.GetRandomBuilding();
                if (!CardIDs.Contains(cardID))
                {
                    CardIDs.Add(cardID);
                }
            }

            for (int i = 0; i < CardSockets.Count; i++)
            {
                var card = GameData.Instance.SpawnCard(CardIDs[i], CardSockets[i], true);
                CurrentCards.Add(card);
            }
        }

        private void Update()
        {
            RefreshText.text = GameConfig.Instance.CoinsRefresh.ToString();
        }
    }
}