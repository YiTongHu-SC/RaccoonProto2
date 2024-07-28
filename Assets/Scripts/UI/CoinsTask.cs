using System;
using Raccoon;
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
        [SerializeField] private Button TaskButton;
        private int TaskID { get; set; }
        private bool IsActive { get; set; }
        private bool IsPanelOpen { get; set; }
        private CardPackDataStruct CurrentCardPack => CoinsTaskData.CardPackDataStructs[TaskID];
        private int _currentCost;

        private void Start()
        {
            TaskID = 0;
            RefreshTask();
            SetActive(false);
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
            GameData.Instance.SpawnCardPack(CurrentCardPack.CardPackID, CardPackSocket, true);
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
            TaskID++;
            RefreshTask();
            CloseCardPackPanel();
        }

        private void UnlockCards()
        {
            foreach (var cardIds in CurrentCardPack.UnLockCards)
            {
                GameData.Instance.GameProcessManager.UnlockItem(cardIds);
            }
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