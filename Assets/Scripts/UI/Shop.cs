using System;
using System.Collections.Generic;
using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopCard
    {
        public Transform Socket;
        public CardUI Card;
        public bool IsLocked => _isActive && Card.IsLockedInShop;
        private bool _isActive = false;

        public void SetCard(CardUI card)
        {
            Card = card;
            _isActive = true;
        }

        public void Reset()
        {
            if (IsLocked) return;
            Card?.KillSelf();
            _isActive = false;
        }
    }

    public class ShopCardPool
    {
        public List<Transform> CardSockets = new();
        private readonly List<int> _currentCardIDs = new();
        private readonly List<ShopCard> _shopCards = new();
        public int CardNum { get; private set; }
        public CardPoolData CardPoolData;

        public void Init()
        {
            foreach (var socket in CardSockets)
            {
                _shopCards.Add(new ShopCard()
                {
                    Socket = socket
                });
            }

            CardNum = CardSockets.Count;
        }

        private void ResetPool()
        {
            foreach (var shopCard in _shopCards)
            {
                shopCard.Reset();
            }

            _currentCardIDs.Clear();
        }

        public void RefreshCards()
        {
            ResetPool();
            foreach (var shopCard in _shopCards)
            {
                if (shopCard.IsLocked) continue;
                var isFindCard = false;
                while (!isFindCard)
                {
                    int cardID = GameData.Instance.ItemDataManager.GetRandomBuilding();
                    if (!_currentCardIDs.Contains(cardID))
                    {
                        var card = GameData.Instance.SpawnCard(cardID, shopCard.Socket, true);
                        shopCard.SetCard(card);
                        _currentCardIDs.Add(cardID);
                        isFindCard = true;
                    }
                }
            }
        }
    }

    public class Shop : MonoBehaviour
    {
        [SerializeField] private List<Transform> CardSockets;
        [SerializeField] private List<CoinsCostUI> CoinsCosts;
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;
        [SerializeField] private Button RefreshButton;
        [SerializeField] private TextMeshProUGUI RefreshText;
        [SerializeField] private CardPoolData CardPoolDataRare;
        [SerializeField] private CardPoolData CardPoolDataCommon;
        private ShopCardPool _cardPoolRare;
        private ShopCardPool _cardPoolCommon;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            GameData.Instance.RegisterShop(this);
            _cardPoolRare = new ShopCardPool();
            _cardPoolCommon = new ShopCardPool();
        }

        private void Start()
        {
            Init();
            OpenShop();
            RefreshShop();
            CloseShop();
        }

        private void Init()
        {
            _cardPoolRare.CardPoolData = CardPoolDataRare;
            _cardPoolCommon.CardPoolData = CardPoolDataCommon;
            _cardPoolRare.CardSockets.Add(CardSockets[0]);
            for (int i = 1; i < CardSockets.Count; i++)
            {
                _cardPoolCommon.CardSockets.Add(CardSockets[i]);
            }

            _cardPoolRare.Init();
            _cardPoolCommon.Init();
        }

        private void OpenShop()
        {
            IsOpen = true;
            OpenPanel();
            GameData.Instance.GameUI.SetItemSlot(false);
            GameData.Instance.TaskManager.SetCompleteEnable(false);
            GameData.Instance.GameManager.SetPauseGame(true);
        }

        public void CloseShop()
        {
            IsOpen = false;
            ClosePanel();
            GameData.Instance.GameUI.SetItemSlot(true);
            GameData.Instance.TaskManager.SetCompleteEnable(true);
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
            GameEvent.Instance.PlaceDoneEvent.EventRaised += CloseShop;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= CloseShop;
        }

        private void ChooseCard()
        {
            if (!IsOpen) return;
            ClosePanel();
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

        /// <summary>
        /// 刷新商店道具
        /// </summary>
        private void RefreshShop()
        {
            _cardPoolRare.RefreshCards();
            _cardPoolCommon.RefreshCards();
        }

        private void Update()
        {
            RefreshText.text = GameConfig.Instance.CoinsRefresh.ToString();
        }
    }
}