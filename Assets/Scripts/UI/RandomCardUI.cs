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
        private int _cost;

        private void Awake()
        {
            _gameUI = GetComponentInParent<GameUI>();
            _cards = new List<CardUI>();
        }

        private void Start()
        {
            _cost = GameConfig.Instance.GachaCost;
            UpdateCost();
            Close();
        }

        private void Update()
        {
            UpdateCost();
        }

        public void TryGetCard()
        {
            if (GameData.Instance.TryCostExp(_cost))
            {
                Panel.SetActive(true);
                AddCards();
            }
        }

        public void Close()
        {
            foreach (var card in _cards)
            {
                LeanPool.Despawn(card);
            }

            _cards.Clear();
            Panel.SetActive(false);
        }

        private void AddCards()
        {
            for (int i = 0; i < 3; i++)
            {
                var card = LeanPool.Spawn(GameData.Instance.CardUIPrefab, CardSocket.transform, false);
                card.SetItem(GameData.Instance.ItemDataManager.BuildingIDs[i]);
                card.SetGameUI(_gameUI);
                card.SetOwner(this);
                _cards.Add(card);
            }
        }

        private void UpdateCost()
        {
            ExpText.text = $"{_cost}/{GameData.Instance.Exp}";
        }
    }
}