using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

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
            ResetPool();
            foreach (var shopCard in _shopCards)
            {
                var isFindCard = false;
                while (!isFindCard)
                {
                    int cardID = _randomCardPool.GetRandomCard();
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
        [SerializeField] private PanelSettingUI PanelSettingUI;
        [SerializeField] private GameObject CancelButton;

        private ShopCardPool _cardPoolCommon;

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
            SetActive(false);
            SetPanelOpen(false);
            CancelButton.SetActive(false);
            GameData.Instance.GameUI.SetMainSocketsEnable(true);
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
            PanelSettingUI.SetEnable(enable);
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
            GameData.Instance.GameUI.SetMainSocketsEnable(false);
        }

        private void OnEnable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised += ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised += OnPlaceDone;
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
            PanelSettingUI.SetEnable(false);
            CancelButton.SetActive(false);
            GameData.Instance.GameUI.SetMainSocketsEnable(true);
            GameData.Instance.GameManager.IsOnEditMode = false;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= ChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= OnPlaceDone;
        }

        private void ChooseCard()
        {
            if (!IsOpen) return;
            HasChooseCard = true;
            SetPanelOpen(false);
            GameData.Instance.GameUI.SetMainSocketsEnable(false);
            CancelButton.SetActive(true);
            GameData.Instance.GameManager.IsOnEditMode = true;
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

        /// <summary>
        /// 跳过
        /// </summary>
        public void Skip()
        {
            HasChooseCard = false;
            GameData.Instance.TaskManager.ConfirmReward();
            GameData.Instance.GameUI.SetItemSlot(true);
            CloseShop();
        }

        private void SetActive(bool active)
        {
            IsActive = active;
        }

        public void CancelChoose()
        {
            HasChooseCard = false;
            SetPanelOpen(true);
            CancelButton.SetActive(false);
            GameData.Instance.GameUI.CancelShopSelect();
            GameData.Instance.GameManager.IsOnEditMode = false;
        }
    }
}