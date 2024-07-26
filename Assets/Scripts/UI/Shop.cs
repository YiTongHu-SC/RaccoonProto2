using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopSlot
    {
        public Transform Socket;
        public CardUI Card;
        public bool IsLocked => Card && Card.IsAlive && Card.IsLockedInShop;
        public bool HasCard { get; set; }

        public void SetCard(CardUI card)
        {
            Card = card;
            HasCard = true;
            Card.RegisterSlot(this);
        }

        public void Reset()
        {
            if (HasCard && IsLocked) return;
            if (HasCard)
            {
                Card.KillSelf();
                Card = null;
            }
            else
            {
                Card = null;
            }
        }
    }

    public class ShopCardPackPool
    {
        public List<Transform> CardSockets = new();
        private readonly List<ShopSlot> _shopCards = new();
        private readonly List<int> _currentCardIDs = new();
        public int CardNum { get; private set; }

        public void Init()
        {
            foreach (var socket in CardSockets)
            {
                _shopCards.Add(new ShopSlot()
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
            return;
            // TODO: 刷新卡包
            foreach (var shopCard in _shopCards)
            {
                if (shopCard.HasCard) continue;
                int cardID = 500000;
                var card = GameData.Instance.SpawnCardPack(cardID, shopCard.Socket, true);
                shopCard.SetCard(card);
                _currentCardIDs.Add(cardID);
            }
        }
    }

    public class ShopCardPool
    {
        public List<Transform> CardSockets = new();
        private readonly List<int> _currentCardIDs = new();
        private readonly List<ShopSlot> _shopCards = new();
        private readonly RandomCardPool _randomCardPool;

        public ShopCardPool(RandomCardPool randomCardPool)
        {
            _randomCardPool = randomCardPool;
        }

        public void Init()
        {
            foreach (var socket in CardSockets)
            {
                _shopCards.Add(new ShopSlot()
                {
                    Socket = socket
                });
            }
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
            Debug.Log($"RefreshCards {this.GetHashCode()}");
            ResetPool();
            foreach (var shopCard in _shopCards)
            {
                if (shopCard.IsLocked) continue;
                var isFindCard = false;
                while (!isFindCard)
                {
                    int cardID = _randomCardPool.GetRandomCard(out var itemType);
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

        // [SerializeField] private List<CoinsCostUI> CoinsCosts;
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;

        // [SerializeField] private Button RefreshButton;
        // [SerializeField] private TextMeshProUGUI RefreshText;
        // private ShopCardPool _cardPoolRare;
        private ShopCardPool _cardPoolCommon;

        // private ShopCardPackPool _cardPackPool;
        private bool IsOpen { get; set; }
        private bool IsActive { get; set; }

        private void Awake()
        {
            GameData.Instance.RegisterShop(this);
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
            IsActive = false;
            // _cardPoolRare = new ShopCardPool(GameData.Instance.RandomCardPoolRare);
            _cardPoolCommon = new ShopCardPool(GameData.Instance.RandomCardPoolCommon);
            // _cardPackPool = new ShopCardPackPool();
            // socket
            // _cardPackPool.CardSockets.Add(CardSockets[0]);
            // _cardPoolRare.CardSockets.Add(CardSockets[1]);
            for (int i = 2; i < CardSockets.Count; i++)
            {
                _cardPoolCommon.CardSockets.Add(CardSockets[i]);
            }

            _cardPoolCommon.Init();
            // _cardPoolRare.Init();
            // _cardPackPool.Init();
        }

        private void OpenShop()
        {
            IsActive = true;
            OpenPanel();
            GameData.Instance.GameUI.SetItemSlot(false);
            GameData.Instance.TaskManager.SetCompleteEnable(false);
            GameData.Instance.GameManager.SetPauseGame(true);
        }

        public void CloseShop()
        {
            IsActive = false;
            ClosePanel();
            GameData.Instance.GameUI.SetItemSlot(true);
            GameData.Instance.TaskManager.SetCompleteEnable(true);
            GameData.Instance.GameManager.SetPauseGame(false);
        }

        private void OpenPanel()
        {
            IsOpen = true;
            ShopPanel.SetActive(IsOpen);
            ShopMask.SetActive(IsOpen);
        }

        private void ClosePanel()
        {
            IsOpen = false;
            ShopPanel.SetActive(IsOpen);
            ShopMask.SetActive(IsOpen);
        }

        public void ClickButton()
        {
            if (!IsActive) return;
            if (IsOpen)
            {
                ClosePanel();
            }
            else
            {
                OpenPanel();
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised += ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised += CloseShop;
            GameEvent.Instance.DayStartEvent.EventRaised += OnDayStart;
        }


        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= CloseShop;
            GameEvent.Instance.DayStartEvent.EventRaised -= OnDayStart;
        }

        private void ChooseCard()
        {
            if (!IsOpen) return;
            ClosePanel();
        }

        public void TryRefreshShop()
        {
            // if (GameData.Instance.TryCostCoins(GameData.Instance.GameCardRecord.GetRefreshPrice()))
            // {
            //     RefreshShop();
            // }
            // else
            // {
            //     GameEvent.Instance.ShowTipEvent.RaiseEvent("金币不足");
            // }
        }

        /// <summary>
        /// 刷新商店道具
        /// </summary>
        private void RefreshShop()
        {
            Debug.Log("RefreshShop");
            // _cardPoolRare.RefreshCards();
            _cardPoolCommon.RefreshCards();
            // _cardPackPool.RefreshCards();
            // GameData.Instance.GameCardRecord.UpdateRefresh();
        }

        private void Update()
        {
            // RefreshText.text = GameData.Instance.GameCardRecord.GetRefreshPrice().ToString();
        }

        private void OnDayStart()
        {
            // GameData.Instance.GameCardRecord.ResetRefresh();
            OpenShop();
            RefreshShop();
        }
    }
}