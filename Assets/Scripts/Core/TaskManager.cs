using System.Collections.Generic;
using System.Linq;
using Matrix.Tools;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    public class TaskData
    {
    }

    public enum TaskType
    {
        Crop,
        Card
    }

    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private GameObject MainSocket;
        [SerializeField] private GameObject TaskDescription;
        [SerializeField] private Button GetRewardButton;
        [SerializeField] private Image TaskImage;
        [SerializeField] private TaskUnlockCropUI TaskUnlockCropUI;
        [SerializeField] private TaskTargetUI TargetUI;
        [SerializeField] private List<TaskProgressUI> TaskProgressList;
        private int CurrentTaskID { get; set; }
        private TaskStatus CurrentStatus { get; set; }
        private int _currentCropID;
        private int _cropUnLockIndex;
        private TaskType _currentTaskType;
        private CompTaskDataStruct TaskData => GameData.Instance.TaskDataManager.AllTask[_currentCropID];

        private enum TaskStatus
        {
            DeActive,
            Idle,
            Complete,
            Open
        }

        private void Awake()
        {
            GameData.Instance.RegisterTaskManager(this);
        }

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            CurrentTaskID = 0;
            _currentCropID = 0;
            _cropUnLockIndex = 0;
            RefreshTask();
            SetStatus(TaskStatus.DeActive);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised += GetFood;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised -= GetFood;
        }

        private void GetFood(int foodID)
        {
            Debug.Log("GetFood");
            if (CurrentStatus != TaskStatus.Idle) return;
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
                case TaskStatus.DeActive:
                    MainSocket.gameObject.SetActive(false);
                    break;
                case TaskStatus.Idle:
                    MainSocket.gameObject.SetActive(true);
                    EnableTrigger(true);
                    GetRewardButton.gameObject.SetActive(false);
                    TaskDescription.SetActive(true);
                    TaskUnlockCropUI.gameObject.SetActive(false);
                    GameData.Instance.GameManager.SetPauseGame(false);
                    TargetUI.SetActive(false);
                    break;
                case TaskStatus.Complete:
                    GetRewardButton.gameObject.SetActive(true);
                    TaskDescription.SetActive(false);
                    TargetUI.SetActive(true);
                    TargetUI.SetUnlock(ItemUnlockStatus.Unlock);
                    break;
                case TaskStatus.Open:
                    switch (_currentTaskType)
                    {
                        case TaskType.Crop:
                            TaskUnlockCropUI.gameObject.SetActive(true);
                            GameData.Instance.GameManager.SetPauseGame(true);
                            GameData.Instance.GameProcessManager.UnlockItem(_currentCropID);
                            break;
                        case TaskType.Card:
                            GameData.Instance.Shop.RefreshShop();
                            GameData.Instance.Shop.OpenCardSelect();
                            break;
                    }

                    break;
            }
        }

        private void RefreshTask()
        {
            SetStatus(TaskStatus.Idle);
            // 随机礼物
            if (_cropUnLockIndex >= GameData.Instance.ItemDataManager.CropIDs.Count - 1)
            {
                _currentTaskType = TaskType.Card;
            }
            else if (_cropUnLockIndex < 3)
            {
                _currentTaskType = TaskType.Crop;
            }
            else
            {
                switch (CurrentTaskID % 3)
                {
                    case 0:
                    case 1:
                        _currentTaskType = TaskType.Card;
                        break;
                    case 2:
                        _currentTaskType = TaskType.Crop;
                        break;
                }
            }

            switch (_currentTaskType)
            {
                case TaskType.Card:
                    TargetUI.SetTaskType(TaskType.Card);
                    var randomTasks = GetRandomTask();
                    for (int i = 0; i < TaskProgressList.Count; i++)
                    {
                        if (i < randomTasks.Count)
                        {
                            TaskProgressList[i].gameObject.SetActive(true);
                            TaskProgressList[i].SetTask(randomTasks[i]);
                        }
                        else
                        {
                            TaskProgressList[i].ResetTask();
                            TaskProgressList[i].gameObject.SetActive(false);
                        }
                    }

                    break;
                case TaskType.Crop:
                    // 解锁作物
                    TargetUI.SetTaskType(TaskType.Crop);
                    _cropUnLockIndex++;
                    _currentCropID = GameData.Instance.ItemDataManager.CropIDs[_cropUnLockIndex];
                    TargetUI.SetCropImage(_currentCropID);
                    TaskUnlockCropUI.SetCrop(_currentCropID);
                    for (int i = 0; i < TaskProgressList.Count; i++)
                    {
                        if (i < TaskData.TaskDataStructs.Count)
                        {
                            TaskProgressList[i].gameObject.SetActive(true);
                            TaskProgressList[i].SetTask(TaskData.TaskDataStructs[i]);
                        }
                        else
                        {
                            TaskProgressList[i].ResetTask();
                            TaskProgressList[i].gameObject.SetActive(false);
                        }
                    }

                    break;
            }

            TargetUI.SetUnlock(ItemUnlockStatus.Locked);
            RefreshProgress();
        }

        /// <summary>
        /// 随机任务
        /// 任务条目数量与主线任务相同
        /// 任务价值与各自条目相等
        /// </summary>
        /// <returns></returns>
        private List<TaskDataStruct> GetRandomTask()
        {
            var res = new List<TaskDataStruct>();
            List<int> unlockCrops = GameData.Instance.ItemDataManager.CropIDs.GetRange(0, _cropUnLockIndex).ToList();
            unlockCrops.Shuffle();
            for (int i = 0; i < TaskData.TaskDataStructs.Count; i++)
            {
                var targetCrop = unlockCrops[i];
                var targetFood = GameData.Instance.ItemDataManager.CropDataDict[targetCrop];
                var targetNum = TaskData.TotalVal /
                                GameData.Instance.ItemDataManager.GetItemPrice(targetFood.FoodItemID);
                res.Add(new TaskDataStruct()
                {
                    CropID = targetCrop,
                    MaxCount = targetNum
                });
            }

            return res;
        }

        public void OpenTaskRewards()
        {
            SetStatus(TaskStatus.Open);
        }

        public void ConfirmReward()
        {
            CurrentTaskID += 1;
            CurrentTaskID = Mathf.Clamp(CurrentTaskID, 0, GameData.Instance.TaskDataManager.AllTask.Count - 1);
            RefreshTask();
        }

        public void EnableTrigger(bool enable)
        {
            GetRewardButton.interactable = enable;
        }

        public void OpenTask()
        {
            SetStatus(TaskStatus.Idle);
        }
    }
}