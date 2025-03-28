using System.Collections.Generic;
using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CoinsTaskData
    {
        public int TaskID;
        public bool IsCompleted;
    }

    public class CoinsTask : MonoBehaviour
    {
        [SerializeField] private GameObject TaskPanel;
        [SerializeField] private Transform CardPackSocket;
        [SerializeField] private Transform CardSocket;
        [SerializeField] private Button TaskButton;
        [SerializeField] private Button ConfirmButton;
        [SerializeField] private GameObject GameCompleteTest;
        [SerializeField] private CoinsCostUI CostUI;
        [SerializeField] private CoinsTaskProgress CoinsTaskProgress;
        private CardUI _cardPack;
        private bool IsUnlockCardOpen { get; set; }
        private PlaceVFX _placeVfx;
        private List<CardUI> _unlockCards;
        private int TaskID { get; set; }
        private bool IsPanelOpen { get; set; }
        private CardPackDataStruct CurrentCardPack => GameData.Instance.TaskDataManager.AllCardPackTask[TaskID];
        private long _currentCost;
        private int _maxTaskNum;
        private bool IsCompleted { get; set; }

        private void Awake()
        {
            _unlockCards = new List<CardUI>();
        }

        private void Start()
        {
            TaskID = 0;
            IsCompleted = false;
            IsUnlockCardOpen = false;
            _maxTaskNum = GameData.Instance.TaskDataManager.AllCardPackTask.Count - 1;
            RefreshTask();
            ConfirmButton.gameObject.SetActive(false);
            GameCompleteTest.gameObject.SetActive(false);
            CloseCardPackPanel();
            GameData.Instance.RegisterTaskCoins(this);
        }

        private void RefreshTask()
        {
            _currentCost = GameData.Instance.GameCardRecord.GetPrice(CurrentCardPack.CardPackID);
            CostUI.SetCoins(_currentCost);
            CoinsTaskProgress.SetCoins(_currentCost);
            _cardPack = GameData.Instance.SpawnCardPack(CurrentCardPack.CardPackID, CardPackSocket);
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
            GameData.Instance.GameUI.SetItemSlot(false);
        }

        private void CloseCardPackPanel()
        {
            if (IsUnlockCardOpen) return;
            IsPanelOpen = false;
            TaskPanel.SetActive(false);
            CardPackSocket.gameObject.SetActive(false);
            GameData.Instance.GameManager.SetPauseGame(false);
            GameData.Instance.GameUI.SetItemSlot(true);
        }

        private void OnPurchaseCardPack()
        {
            IsUnlockCardOpen = true;
            UnlockCards();
            ConfirmButton.gameObject.SetActive(true);
            if (TaskID == _maxTaskNum)
            {
                GameCompleteTest.gameObject.SetActive(true);
                CloseCoinsTask();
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
            IsUnlockCardOpen = false;
            _placeVfx.KillSelf();
            ConfirmButton.gameObject.SetActive(false);
            GameCompleteTest.gameObject.SetActive(false);
            foreach (var card in _unlockCards)
            {
                card.KillSelf();
            }

            _unlockCards.Clear();
            if (TaskID == 1)
            {
                GameEvent.Instance.OnTaskOpenEvent.RaiseEvent();
            }

            // 更新任务ID
            TaskID++;
            TaskID = Mathf.Clamp(TaskID, 0, _maxTaskNum);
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

        // public void EnableTrigger(bool enable)
        // {
        //     TaskButton.interactable = enable;
        // }

        public CoinsTaskData GetCoinsTaskData()
        {
            var coinsTaskData = new CoinsTaskData()
            {
                TaskID = TaskID,
                IsCompleted = IsCompleted
            };
            return coinsTaskData;
        }

        public void LoadCoinsTaskData(CoinsTaskData coinsTaskData)
        {
            TaskID = coinsTaskData.TaskID;
            IsCompleted = coinsTaskData.IsCompleted;
            if (IsCompleted)
            {
                CloseCoinsTask();
                return;
            }

            if (_cardPack && _cardPack.IsAlive)
            {
                _cardPack.ForceKillSelf();
            }

            RefreshTask();
        }

        private void CloseCoinsTask()
        {
            CoinsTaskProgress.gameObject.SetActive(false);
            IsCompleted = true;
        }
    }
}