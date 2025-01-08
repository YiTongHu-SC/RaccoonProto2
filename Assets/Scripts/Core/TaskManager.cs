using System;
using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using Matrix.Tools;
using Raccoon.Singletons;
using UI;
using UnityEngine;

namespace Raccoon.Core
{
    public enum TaskType
    {
        Crop,
        Card
    }


    public class TaskSavingData
    {
        public int CurrentCropID;
        public int CropUnLockIndex;
        public TaskType CurrentTaskType;
        public TaskManager.TaskStatus TaskStatus;
        public List<TaskProgressData> TaskProgressDataList = new();
    }

    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private GameObject MainSocket;
        [SerializeField] private TaskUnlockCropUI TaskUnlockCropUI;
        [SerializeField] private TaskTargetUI TargetUI;
        [SerializeField] private List<TaskProgressUI> TaskProgressList;
        [SerializeField] private Localize TaskLocalize;
        private int CurrentTaskID { get; set; }
        private TaskStatus CurrentStatus { get; set; }
        private int _currentCropID;
        private int _cropUnLockIndex;
        private TaskType _currentTaskType;
        private CompTaskDataStruct TaskData => GameData.Instance.TaskDataManager.AllTask[_currentCropID];

        public enum TaskStatus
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
            GameEvent.Instance.OnTaskOpenEvent.EventRaised += OpenTask;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised -= GetFood;
            GameEvent.Instance.OnTaskOpenEvent.EventRaised -= OpenTask;
        }

        private void GetFood(int foodID, long foodNum)
        {
            if (CurrentStatus != TaskStatus.Idle) return;
            foreach (var taskProgress in TaskProgressList)
            {
                taskProgress.UpdateProgress(foodID, foodNum);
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
#if UNITY_EDITOR
            Debug.Log($"SetStatus {CurrentStatus}");
#endif
            switch (CurrentStatus)
            {
                case TaskStatus.DeActive:
                    MainSocket.gameObject.SetActive(false);
                    break;
                case TaskStatus.Idle:
                    TaskLocalize.Term = "UI_TaskTipIdle";
                    MainSocket.gameObject.SetActive(true);
                    TaskUnlockCropUI.gameObject.SetActive(false);
                    GameData.Instance.GameManager.SetPauseGame(false);
                    TargetUI.SetActive(false);
                    break;
                case TaskStatus.Complete:
                    TaskLocalize.Term = "UI_TaskTipComplete";
                    MainSocket.gameObject.SetActive(true);
                    TargetUI.SetActive(true);
                    break;
                case TaskStatus.Open:
                    MainSocket.gameObject.SetActive(true);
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
            else if (_cropUnLockIndex < 3 || GameData.Instance.GameProcessManager.UnlockedBuildingNum < 3)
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
            int startIndex = Mathf.Clamp(_cropUnLockIndex - GameConfig.Instance.ResentTaskNum + 1, 0, _cropUnLockIndex);
            int count = _cropUnLockIndex - startIndex + 1;
            List<int> unlockCrops = GameData.Instance.ItemDataManager.CropIDs.GetRange(startIndex, count).ToList();
            unlockCrops.Shuffle();
            for (int i = 0; i < TaskData.TaskDataStructs.Count; i++)
            {
                var targetCrop = unlockCrops[i];
                var targetFood = GameData.Instance.ItemDataManager.CropDataDict[targetCrop];
                var targetNum = Convert.ToInt64(TaskData.TotalVal /
                                                GameData.Instance.ItemDataManager.GetItemPrice(targetFood.FoodItemID));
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
            if (CurrentStatus == TaskStatus.Complete)
            {
                SetStatus(TaskStatus.Open);
                GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.UI);
            }
            else
            {
                GameEvent.Instance.ShowTipEvent.RaiseEvent("Tip_TaskRewardTip");
                GameEvent.Instance.SoundEffectEvent.RaiseEvent(SoundType.Error);
            }
        }

        public void ConfirmReward()
        {
            CurrentTaskID += 1;
            RefreshTask();
        }

        public void OpenTask()
        {
            SetStatus(TaskStatus.Idle);
        }

        public TaskSavingData GetTaskSavingData()
        {
            var taskSavingData = new TaskSavingData()
            {
                TaskStatus = CurrentStatus,
                CurrentCropID = _currentCropID,
                CropUnLockIndex = _cropUnLockIndex,
                CurrentTaskType = _currentTaskType
            };
            taskSavingData.TaskProgressDataList.Clear();
            foreach (var taskProgressUI in TaskProgressList)
            {
                taskSavingData.TaskProgressDataList.Add(taskProgressUI.GetTaskProgressData());
            }

            return taskSavingData;
        }

        /// <summary>
        /// 从存档加载任务进度
        /// </summary>
        /// <param name="taskSavingData"></param>
        public void LoadTaskSavingData(TaskSavingData taskSavingData)
        {
            SetStatus(taskSavingData.TaskStatus);
            for (int i = 0; i < taskSavingData.TaskProgressDataList.Count; i++)
            {
                TaskProgressList[i].LoadTaskProgressData(taskSavingData.TaskProgressDataList[i]);
            }

            _currentCropID = taskSavingData.CurrentCropID;
            _cropUnLockIndex = taskSavingData.CropUnLockIndex;
            _currentTaskType = taskSavingData.CurrentTaskType;
            switch (_currentTaskType)
            {
                case TaskType.Card:
                    TargetUI.SetTaskType(TaskType.Card);
                    break;
                case TaskType.Crop:
                    // 解锁作物
                    TargetUI.SetTaskType(TaskType.Crop);
                    TargetUI.SetCropImage(_currentCropID);
                    TaskUnlockCropUI.SetCrop(_currentCropID);
                    break;
            }
        }

        public void CompleteCurrentTask()
        {
            SetStatus(TaskStatus.Complete);
        }
    }
}