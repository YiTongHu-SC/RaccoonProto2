using System;
using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class RandomCardUI : MonoBehaviour
    {
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject CardSocket;
        [SerializeField] private TextMeshProUGUI ExpText;
        private GameUI _gameUI;
        private List<CardUI> _cards;
        private List<int> CardIDs { get; set; }
        private int _cost;
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _gameUI = GetComponentInParent<GameUI>();
            _cards = new List<CardUI>();
            CardIDs = new List<int>();
        }

        private void Start()
        {
            _cost = GameConfig.Instance.GachaCost;
            UpdateCost();
            Close();
        }

        private void SetOpen(bool open)
        {
            IsOpen = open;
            Panel.SetActive(open);
            GameData.Instance.GameManager.PauseGame(open);
        }

        private void Update()
        {
            UpdateCost();
        }

        public void TryGetCard()
        {
            if (IsOpen) return;
            if (GameData.Instance.TryCostExp(_cost))
            {
                AddRandomCards();
                SetOpen(true);
            }
        }

        public void Close()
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

        private void UpdateCost()
        {
            ExpText.text = $"{_cost}/{GameData.Instance.Exp}";
        }
    }
}