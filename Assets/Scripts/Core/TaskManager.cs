using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    public enum TaskType
    {
        Crop,
        Card
    }

    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private GameObject TaskDescription;
        [SerializeField] private GameObject Reward;
        [SerializeField] private GameObject RewardMask;
        [SerializeField] private TaskData TaskData;
        [SerializeField] private Button GetRewardButton;

        [SerializeField] private Image TaskImage;

        // [SerializeField] private Image UnlockImage;
        [SerializeField] private Image RewardImage;
        [SerializeField] private Color UnlockColor;

        private TaskTargetUI _targetUI;

        private Material _taskMaterial;

        // private Material _unlockMaterial;
        private static readonly int FlickerFreq = Shader.PropertyToID("_FlickerFreq");
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        private int CurrentTaskID { get; set; }
        private CompTaskDataStruct CurrentTaskData => TaskData.AllTask[CurrentTaskID];
        public TaskStatus CurrentStatus { get; private set; }
        private List<TaskProgressUI> TaskProgressList { get; set; }

        public enum TaskStatus
        {
            Idle,
            Complete,
            Open
        }

        private void Awake()
        {
            _taskMaterial = Instantiate(TaskImage.material);
            // _unlockMaterial = Instantiate(UnlockImage.material);
            TaskImage.material = _taskMaterial;
            // UnlockImage.material = _unlockMaterial;
            _targetUI = GetComponentInChildren<TaskTargetUI>();
            GameData.Instance.RegisterTaskManager(this);
            TaskProgressList = GetComponentsInChildren<TaskProgressUI>().ToList();
        }

        private void Start()
        {
            CurrentTaskID = 0;
            RefreshTask();
        }

        private void SetFlicker(bool enable)
        {
            _taskMaterial.SetFloat(FlickerFreq, enable ? 0.8f : 0);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised += GetFood;
            GetRewardButton.onClick.AddListener(CompleteTask);
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised -= GetFood;
            GetRewardButton.onClick.RemoveListener(CompleteTask);
        }

        private void GetFood(int foodID)
        {
            foreach (var taskProgress in TaskProgressList)
            {
                taskProgress.UpdateProgress(foodID);
            }

            if (TaskProgressList.All(x => x.IsComplete))
            {
                SetStatus(TaskStatus.Complete);
            }
        }

        private void RefreshProgress()
        {
            switch (CurrentStatus)
            {
                case TaskStatus.Idle:
                    foreach (var taskProgress in TaskProgressList)
                    {
                        taskProgress.RefreshTask();
                    }

                    break;
            }
        }

        private void SetStatus(TaskStatus taskStatus)
        {
            CurrentStatus = taskStatus;
            switch (CurrentStatus)
            {
                case TaskStatus.Idle:
                    SetFlicker(false);
                    EnableTrigger(true);
                    GetRewardButton.gameObject.SetActive(false);
                    TaskDescription.SetActive(true);
                    Reward.SetActive(false);
                    RewardMask.SetActive(false);
                    GameData.Instance.GameManager.SetPauseGame(false);
                    _targetUI.SetActive(false);
                    break;
                case TaskStatus.Complete:
                    SetFlicker(true);
                    GetRewardButton.gameObject.SetActive(true);
                    TaskDescription.SetActive(false);
                    _targetUI.SetActive(true);
                    _targetUI.SetUnlock(ItemUnlockStatus.Unlock);
                    break;
                case TaskStatus.Open:
                    Reward.SetActive(true);
                    RewardMask.SetActive(true);
                    GameData.Instance.GameManager.SetPauseGame(true);
                    break;
            }
        }

        private void RefreshTask()
        {
            SetStatus(TaskStatus.Idle);
            for (int i = 0; i < TaskProgressList.Count; i++)
            {
                if (i < CurrentTaskData.TaskDataStructs.Count)
                {
                    TaskProgressList[i].gameObject.SetActive(true);
                    TaskProgressList[i].SetTask(CurrentTaskData.TaskDataStructs[i]);
                }
                else
                {
                    TaskProgressList[i].gameObject.SetActive(false);
                }
            }

            _targetUI.SetTarget(CurrentTaskData);
            _targetUI.SetUnlock(ItemUnlockStatus.Locked);
            if (CurrentTaskData.TaskType == TaskType.Crop)
            {
                RewardImage.sprite = GameData.Instance.ItemDataManager.GetSprite(CurrentTaskData.UnLockCrop);
            }

            RefreshProgress();
        }

        private void CompleteTask()
        {
            switch (CurrentTaskData.TaskType)
            {
                case TaskType.Crop:
                    if (CurrentStatus == TaskStatus.Complete)
                    {
                        SetStatus(TaskStatus.Open);
                        GameData.Instance.GameProcessManager.UnlockItem(CurrentTaskData.UnLockCrop);
                    }

                    break;
                case TaskType.Card:
                    GameData.Instance.Shop.RefreshShop();
                    GameData.Instance.Shop.OpenCardSelect();
                    break;
            }
        }

        public void ConfirmReward()
        {
            CurrentTaskID += 1;
            RefreshTask();
        }

        public void EnableTrigger(bool enable)
        {
            GetRewardButton.interactable = enable;
        }
    }
}