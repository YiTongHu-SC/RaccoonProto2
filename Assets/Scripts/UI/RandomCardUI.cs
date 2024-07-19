using System;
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
        [SerializeField] private GameObject ChooseCardMask;
        [SerializeField] private Transform CardSocket;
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

        private void SetPanel(bool enable)
        {
            IsOpen = enable;
            Panel.SetActive(enable);
            ChooseCardMask.SetActive(enable);
        }

        public void GetRandomCards()
        {
            AddRandomCards();
            SetPanel(true);
            _gameUI.SetItemSlot(false);
        }

        private void CloseCards()
        {
            foreach (var card in _cards)
            {
                LeanPool.Despawn(card);
            }

            _cards.Clear();
            SetPanel(false);
            _gameUI.SetItemSlot(true);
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
            var card = LeanPool.Spawn(GameData.Instance.CardUIPrefab, CardSocket, false);
            card.SetItem(cardId);
            card.SetGameUI(_gameUI);
            card.SetOwner(this);
            _cards.Add(card);
        }

        private void PlaceComplete()
        {
            CloseCards();
            _taskManager.PlaceComplete();
        }

        private void OnEnable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised += OnChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised += PlaceComplete;
        }

        private void OnDisable()
        {
            GameEvent.Instance.ChooseCardEvent.EventRaised -= OnChooseCard;
            GameEvent.Instance.PlaceDoneEvent.EventRaised -= PlaceComplete;
        }

        private void OnChooseCard()
        {
            _taskManager.Place();
            SetPanel(false);
        }
    }
}