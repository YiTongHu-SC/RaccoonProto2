using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopSlot
    {
        public Transform Socket;
        public CardUI Card;
        public bool HasCard { get; set; }

        public void SetCard(CardUI card)
        {
            HasCard = true;
            Card = card;
            Card.RegisterSlot(this);
        }

        public void Reset()
        {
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
                var isFindCard = false;
                while (!isFindCard)
                {
                    int cardID = _randomCardPool.GetRandomCard(out var itemType);
                    if (!_currentCardIDs.Contains(cardID))
                    {
                        var card = GameData.Instance.SpawnCard(cardID, shopCard.Socket, false, true);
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
        [SerializeField] private GameObject ShopPanel;
        [SerializeField] private GameObject ShopMask;
        private ShopCardPool _cardPoolCommon;
        private static readonly int GiftActive = Animator.StringToHash("IsActive");

        private bool IsOpen { get; set; }
        private bool IsActive { get; set; }
        public bool HasChooseCard { get; set; }

        private void Awake()
        {
            GameData.Instance.RegisterShop(this);
        }

        private void Start()
        {
            Init();
            SetPanelOpen(true);
            // RefreshShop();
            SetActive(false);
            SetPanelOpen(false);
        }

        private void Init()
        {
            GameData.Instance.Shop = this;
            HasChooseCard = false;
            _cardPoolCommon = new ShopCardPool(GameData.Instance.RandomCardPoolCommon);
            for (int i = 2; i < CardSockets.Count; i++)
            {
                _cardPoolCommon.CardSockets.Add(CardSockets[i]);
            }

            _cardPoolCommon.Init();
        }

        private void SetPanelOpen(bool enable)
        {
            IsOpen = enable;
            ShopPanel.SetActive(enable);
            ShopMask.SetActive(enable);
            GameData.Instance.TaskManager.EnableTrigger(!enable);
            GameData.Instance.CoinsTask.EnableTrigger(!enable);
            GameData.Instance.GameManager.SetPauseGame(enable);
        }

        public void OpenCardSelect()
        {
            if (HasChooseCard) return;
            if (!IsActive)
            {
                // GameEvent.Instance.ShowTipEvent.RaiseEvent("已领取");
                return;
            }

            GameData.Instance.GameUI.SetItemSlot(false);
            SetPanelOpen(true);
        }

        private void OnEnable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised += ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised += OnPlaceDone;
            GameEvent.Instance.DayStartEvent.EventRaised += RefreshShop;
        }

        private void OnPlaceDone()
        {
            if (!HasChooseCard) return;
            HasChooseCard = false;
            GameData.Instance.TaskManager.ConfirmReward();
            GameData.Instance.GameUI.SetItemSlot(true);
            CloseShop();
        }

        private void CloseShop()
        {
            IsOpen = false;
            SetActive(false);
            ShopPanel.SetActive(false);
            ShopMask.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= OnPlaceDone;
            // GameEvent.Instance.DayStartEvent.EventRaised -= OnRefreshShop;
        }

        private void ChooseCard()
        {
            if (!IsOpen) return;
            HasChooseCard = true;
            SetPanelOpen(false);
        }

        /// <summary>
        /// 刷新商店道具
        /// </summary>
        public void RefreshShop()
        {
            if (IsActive) return;
            Debug.Log("RefreshShop");
            _cardPoolCommon.RefreshCards();
            SetActive(true);
        }

        private void SetActive(bool active)
        {
            IsActive = active;
        }
    }
}