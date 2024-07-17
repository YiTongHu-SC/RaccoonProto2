using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Core;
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
        private TaskManager _taskManager;
        private GameUI _gameUI;
        private List<CardUI> _cards;
        private List<int> CardIDs { get; set; }
        private bool IsOpen { get; set; }

        private void Awake()
        {
            _taskManager = GetComponent<TaskManager>();
            _gameUI = GetComponentInParent<GameUI>();
            _cards = new List<CardUI>();
            CardIDs = new List<int>();
        }

        private void Start()
        {
            CloseCards();
        }

        private void SetPanel(bool open)
        {
            IsOpen = open;
            Panel.SetActive(open);
        }

        public void GetRandomCards()
        {
            GameData.Instance.GameManager.PauseGame(true);
            AddRandomCards();
            SetPanel(true);
        }

        private void CloseCards()
        {
            foreach (var card in _cards)
            {
                LeanPool.Despawn(card);
            }

            _cards.Clear();
            SetPanel(false);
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

        public void ClosePanel()
        {
            SetPanel(false);
        }

        public void PlaceComplete()
        {
            CloseCards();
            _taskManager.RefreshTask();
            GameData.Instance.GameManager.PauseGame(false);
        }
    }
}