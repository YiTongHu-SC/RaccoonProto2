using System.Collections;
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
        [SerializeField] private GameObject ChooseCancelButton;
        [SerializeField] private GameObject CancelOpenButton;
        private bool IsRefreshed { get; set; }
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
            IsActive = false;
            SetPanelOpen(false);
            ChooseCancelButton.SetActive(false);
            CancelOpenButton.SetActive(false);
            GameData.Instance.GameUI.SetMainSocketsEnable(true);
        }

        private void Init()
        {
            IsRefreshed = false;
            GameData.Instance.Shop = this;
            HasChooseCard = false;
            _cardPoolCommon = new ShopCardPool(GameData.Instance.RandomCardPoolCommon);
            foreach (var t in CardSockets)
            {
                _cardPoolCommon.CardSockets.Add(t);
            }

            _cardPoolCommon.Init();
        }

        private void SetPanelOpen(bool enable)
        {
            IsOpen = enable;
            CancelOpenButton.SetActive(true);
            PanelSettingUI.SetEnable(enable);
            // GameData.Instance.CoinsTask.EnableTrigger(!enable);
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
            IsRefreshed = false;
            GameData.Instance.TaskManager.ConfirmReward();
            GameData.Instance.GameUI.SetItemSlot(true);
            CloseShop();
        }

        private void CloseShop()
        {
            IsOpen = false;
            IsActive = false;
            PanelSettingUI.SetEnable(false);
            ChooseCancelButton.SetActive(false);
            CancelOpenButton.SetActive(false);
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
            // 这里延迟一点再关闭，防止在同一帧内将建筑放到地面上了
            StartCoroutine(ChooseCardDelay());
        }

        IEnumerator ChooseCardDelay()
        {
            yield return new WaitForSeconds(0.1f);
            if (!IsOpen) yield break;
            HasChooseCard = true;
            SetPanelOpen(false);
            GameData.Instance.GameUI.SetMainSocketsEnable(false);
            ChooseCancelButton.SetActive(true);
            CancelOpenButton.SetActive(false);
            GameData.Instance.GameManager.IsOnEditMode = true;
        }

        /// <summary>
        /// 刷新商店道具
        /// </summary>
        public void RefreshShop()
        {
            IsActive = true;
            if (IsRefreshed) return;
            _cardPoolCommon.RefreshCards();
            IsRefreshed = true;
        }

        /// <summary>
        /// 跳过
        /// </summary>
        public void Skip()
        {
            HasChooseCard = false;
            IsRefreshed = false;
            GameData.Instance.TaskManager.ConfirmReward();
            GameData.Instance.GameUI.SetItemSlot(true);
            CloseShop();
        }

        /// <summary>
        /// 取消打开
        /// </summary>
        public void CancelOpen()
        {
#if UNITY_EDITOR
            Debug.Log("Shop cancelled");
#endif
            CloseShop();
            HasChooseCard = false;
            IsRefreshed = true;
            IsActive = true;
            GameData.Instance.GameUI.SetItemSlot(true);
            GameData.Instance.GameManager.SetPauseGame(false);
            GameData.Instance.TaskManager.CompleteCurrentTask();
        }

        public void CancelChoose()
        {
            HasChooseCard = false;
            SetPanelOpen(true);
            ChooseCancelButton.SetActive(false);
            CancelOpenButton.SetActive(true);
            GameData.Instance.GameUI.CancelShopSelect();
            GameData.Instance.GameManager.IsOnEditMode = false;
        }
    }
}