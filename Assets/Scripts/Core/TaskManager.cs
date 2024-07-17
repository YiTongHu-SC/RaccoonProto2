using System;
using Raccoon.Singletons;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private Image ProgressImage;
        [SerializeField] private TextMeshProUGUI TaskDescriptionText;
        [SerializeField] private TextMeshProUGUI TaskProgressText;
        [SerializeField] private TaskData TaskData;
        private RandomCardUI _randomCardUI;
        private Button _button;
        private int CurrentTaskID { get; set; }
        private int CurrentTaskCount { get; set; }
        private TaskDataStruct CurrentTaskData => TaskData.TaskDataStructs[CurrentTaskID];
        private TaskStatus CurrentStatus { get; set; }

        private enum TaskStatus
        {
            Idle,
            Complete
        }

        private void Awake()
        {
            _button = GetComponentInChildren<Button>();
            _randomCardUI = GetComponent<RandomCardUI>();
        }

        private void Start()
        {
            CurrentTaskID = 0;
            CurrentTaskCount = 0;
            CurrentStatus = TaskStatus.Idle;
            RefreshProgress();
        }

        private void OnEnable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised += GetFood;
            _button.onClick.AddListener(CompleteTask);
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised -= GetFood;
            _button.onClick.RemoveListener(CompleteTask);
        }

        private void GetFood(int foodID)
        {
            if (foodID == CurrentTaskData.FoodID)
            {
                CurrentTaskCount += 1;
                RefreshProgress();
            }
        }

        private void RefreshProgress()
        {
            ProgressImage.fillAmount =
                Mathf.Clamp01((float)CurrentTaskCount / CurrentTaskData.MaxCount);
            TaskProgressText.text = $"{CurrentTaskCount}/{CurrentTaskData.MaxCount}";
            if (CurrentTaskCount == CurrentTaskData.MaxCount)
            {
                SetStatus(TaskStatus.Complete);
            }
        }

        private void SetStatus(TaskStatus taskStatus)
        {
            CurrentStatus = taskStatus;
        }

        public void RefreshTask()
        {
            CurrentTaskCount = 0;
            CurrentTaskID += 1;
            RefreshProgress();
            var foodName = GameData.Instance.ItemDataManager.GetItemData(CurrentTaskData.FoodID).Name;
            TaskDescriptionText.text = $"收获{CurrentTaskData.MaxCount}{foodName}";
        }

        private void CompleteTask()
        {
            if (CurrentStatus == TaskStatus.Complete)
            {
                _randomCardUI.GetRandomCards();
            }
        }
    }
}