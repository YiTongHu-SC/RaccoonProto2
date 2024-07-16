using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class RandomCardUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject CardSocket;
        [SerializeField] private Image BarImage;
        [SerializeField] private TextMeshProUGUI ExpText;
        [SerializeField] private TextMeshProUGUI ChouKaTip;
        [SerializeField] private TextMeshProUGUI BuyTileCoinsText;
        private CardStatus Status { get; set; }
        private GameUI _gameUI;
        private List<CardUI> _cards;
        private List<int> CardIDs { get; set; }
        private int _cost;
        private Button _button;
        private bool IsOpen { get; set; }

        private enum CardStatus
        {
            Idle,
            Full,
            Open,
            Place
        }

        private void Awake()
        {
            _button = GetComponentInChildren<Button>();
            _gameUI = GetComponentInParent<GameUI>();
            _cards = new List<CardUI>();
            CardIDs = new List<int>();
        }

        private void Start()
        {
            _cost = GameConfig.Instance.GachaCost;
            SetStatus(CardStatus.Idle);
            CloseCards();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnTriggerButton);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnTriggerButton);
        }

        private void SetStatus(CardStatus status)
        {
            Status = status;
            switch (status)
            {
                case CardStatus.Idle:
                    ChouKaTip.text = string.Empty;
                    GameData.Instance.GameManager.PauseGame(false);
                    break;
                case CardStatus.Full:
                    ChouKaTip.text = "点我！";
                    break;
                case CardStatus.Open:
                    ChouKaTip.text = string.Empty;
                    BuyTileCoinsText.text = GameConfig.Instance.CoinsBuyCard.ToString();
                    GameData.Instance.GameManager.PauseGame(true);
                    break;
                case CardStatus.Place:
                    ChouKaTip.text = "返回";
                    break;
            }
        }

        private void SetOpen(bool open)
        {
            IsOpen = open;
            Panel.SetActive(open);
        }

        private void Update()
        {
            UpdateBar();
            CheckStatus();
        }

        private void CheckStatus()
        {
            switch (Status)
            {
                case CardStatus.Idle:
                    if (GameData.Instance.Exp >= _cost)
                    {
                        SetStatus(CardStatus.Full);
                    }

                    break;
                case CardStatus.Full:
                    break;
            }
        }

        private void OnTriggerButton()
        {
            switch (Status)
            {
                case CardStatus.Idle:
                    break;
                case CardStatus.Full:
                    OpenCardPanel();
                    SetStatus(CardStatus.Open);
                    break;
                case CardStatus.Open:
                    break;
                case CardStatus.Place:
                    SetOpen(true);
                    SetStatus(CardStatus.Open);
                    break;
            }
        }

        private void OpenCardPanel()
        {
            AddRandomCards();
            SetOpen(true);
        }

        public void CloseCards()
        {
            foreach (var card in _cards)
            {
                LeanPool.Despawn(card);
            }

            _cards.Clear();
            SetOpen(false);
        }

        private void AddRandomCards()
        {
            CardIDs.Clear();
            while (CardIDs.Count < 3)
            {
                int cardId = GameData.Instance.ItemDataManager.GetRandomBuilding();
                if (!CardIDs.Contains(cardId))
                {
                    CardIDs.Add(cardId);
                }
            }

            foreach (var cardID in CardIDs)
            {
                AddCard(cardID);
            }
        }

        private void AddCard(int cardId)
        {
            var card = LeanPool.Spawn(GameData.Instance.CardUIPrefab, CardSocket.transform, false);
            card.SetItem(cardId);
            card.SetGameUI(_gameUI);
            card.SetOwner(this);
            _cards.Add(card);
        }

        private void UpdateBar()
        {
            ExpText.text = $"{GameData.Instance.Exp}/{_cost}";
            switch (Status)
            {
                case CardStatus.Idle:
                    BarImage.fillAmount = Mathf.Clamp01((float)GameData.Instance.Exp / _cost);
                    break;
            }
        }

        public void ClosePanel()
        {
            SetOpen(false);
            SetStatus(CardStatus.Place);
        }

        public void PlaceComplete()
        {
            if (Status == CardStatus.Place)
            {
                SetStatus(CardStatus.Idle);
                CloseCards();
                GameData.Instance.TryCostExp(_cost);
            }
        }

        public void TryBuyCard()
        {
            // TODO: 购买一张地块卡
        }

        public void SkipChooseCard()
        {
            if (Status == CardStatus.Open)
            {
                CloseCards();
                SetStatus(CardStatus.Idle);
                GameData.Instance.TryCostExp(_cost);
            }
        }
    }
}