using System;
using System.Collections.Generic;
using Raccoon;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CoinsTask : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI CoinsCost;
        [SerializeField] private Color ColorActive;
        [SerializeField] private Color ColorDeActive;
        [SerializeField] private CoinsTaskData CoinsTaskData;
        [SerializeField] private GameObject TaskPanel;
        [SerializeField] private Transform CardPackSocket;
        [SerializeField] private Transform CardSocket;
        [SerializeField] private Button TaskButton;
        [SerializeField] private Button ConfirmButton;
        [SerializeField] private GameObject GameCompleteTest;
        private PlaceVFX _placeVfx;
        private List<CardUI> _unlockCards;
        private int TaskID { get; set; }
        private bool IsActive { get; set; }
        private bool IsPanelOpen { get; set; }
        private CardPackDataStruct CurrentCardPack => CoinsTaskData.CardPackDataStructs[TaskID];
        private int _currentCost;
        private int _maxTaskID;

        private void Awake()
        {
            _unlockCards = new List<CardUI>();
        }

        private void Start()
        {
            TaskID = 0;
            _maxTaskID = CoinsTaskData.CardPackDataStructs.Count - 1;
            RefreshTask();
            SetActive(false);
            ConfirmButton.gameObject.SetActive(false);
            GameCompleteTest.gameObject.SetActive(false);
            CloseCardPackPanel();
            GameData.Instance.RegisterTaskCoins(this);
        }

        private void Update()
        {
            if (!IsActive)
            {
                if (GameData.Instance.Coins >= _currentCost)
                {
                    SetActive(true);
                }
            }
        }

        private void SetActive(bool active)
        {
            IsActive = active;
            CoinsCost.color = IsActive ? ColorActive : ColorDeActive;
        }

        private void RefreshTask()
        {
            _currentCost = GameData.Instance.GameCardRecord.GetPrice(CurrentCardPack.CardPackID);
            CoinsCost.text = _currentCost.ToString();
            GameData.Instance.SpawnCardPack(CurrentCardPack.CardPackID, CardPackSocket);
        }

        public void TriggerCardPackTask()
        {
            if (IsPanelOpen)
            {
                CloseCardPackPanel();
            }
            else
            {
                OpenCardPackPanel();
            }
        }

        private void OpenCardPackPanel()
        {
            IsPanelOpen = true;
            TaskPanel.SetActive(true);
            CardPackSocket.gameObject.SetActive(true);
            GameData.Instance.GameManager.SetPauseGame(true);
        }

        private void CloseCardPackPanel()
        {
            IsPanelOpen = false;
            TaskPanel.SetActive(false);
            CardPackSocket.gameObject.SetActive(false);
            GameData.Instance.GameManager.SetPauseGame(false);
        }

        private void OnPurchaseCardPack()
        {
            UnlockCards();
            ConfirmButton.gameObject.SetActive(true);
            if (TaskID == _maxTaskID)
            {
                GameCompleteTest.gameObject.SetActive(true);
            }

            _placeVfx = GameData.Instance.SpawnVfxCelebrate(Vector2.zero);
        }

        private void UnlockCards()
        {
            foreach (var cardIds in CurrentCardPack.UnLockCards)
            {
                GameData.Instance.GameProcessManager.UnlockItem(cardIds);
                var card = GameData.Instance.SpawnCard(cardIds, CardSocket);
                card.EnableUnlockIcon();
                _unlockCards.Add(card);
            }
        }

        public void OnConfirm()
        {
            _placeVfx.KillSelf();
            ConfirmButton.gameObject.SetActive(false);
            GameCompleteTest.gameObject.SetActive(false);
            foreach (var card in _unlockCards)
            {
                card.KillSelf();
            }

            _unlockCards.Clear();
            TaskID++;
            TaskID = Mathf.Clamp(TaskID, 0, _maxTaskID);
            RefreshTask();
            CloseCardPackPanel();
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnPurchaseCardPack.EventRaised += OnPurchaseCardPack;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnPurchaseCardPack.EventRaised -= OnPurchaseCardPack;
        }

        public void EnableTrigger(bool enable)
        {
            TaskButton.interactable = enable;
        }
    }
}