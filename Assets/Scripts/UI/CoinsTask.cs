using System;
using Raccoon;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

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
        private int TaskID { get; set; }
        private bool IsActive { get; set; }
        private bool IsPanelOpen { get; set; }
        private CardPackDataStruct CurrentCardPack => CoinsTaskData.CardPackDataStructs[TaskID];

        private void Start()
        {
            TaskID = 0;
            CoinsCost.text = CoinsTaskData.CardPackDataStructs[TaskID].Cost.ToString();
            SetActive(false);
            CloseCardPackPanel();
            RefreshTask();
        }

        private void Update()
        {
            if (!IsActive)
            {
                if (GameData.Instance.Coins >= CoinsTaskData.CardPackDataStructs[TaskID].Cost)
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
            CoinsCost.text = CoinsTaskData.CardPackDataStructs[TaskID].Cost.ToString();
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
            TaskID++;
            UnlockCards();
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
    }
}