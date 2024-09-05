using System.Collections.Generic;
using System.Linq;
using Matrix.Tools;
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
        [SerializeField] private GameObject MainSocket;
        [SerializeField] private GameObject TaskDescription;
        [SerializeField] private Button GetRewardButton;
        [SerializeField] private Image TaskImage;
        [SerializeField] private Color UnlockColor;
        [SerializeField] private TaskUnlockCropUI TaskUnlockCropUI;

        private TaskTargetUI _targetUI;
        private Material _taskMaterial;
        private static readonly int FlickerFreq = Shader.PropertyToID("_FlickerFreq");
        private static readonly int Color1 = Shader.PropertyToID("_Color");
        private int CurrentTaskID { get; set; }
        public TaskStatus CurrentStatus { get; private set; }
        private List<TaskProgressUI> TaskProgressList { get; set; }
        private float _giftWeight;
        private int _currentCropID;
        private int _unLockIndex;
        private TaskType _currentTask;
        private CompTaskDataStruct _taskData => GameData.Instance.TaskDataManager.AllTask[_currentCropID];

        public enum TaskStatus
        {
            DeActive,
            Idle,
            Complete,
            Open
        }

        private void Awake()
        {
            _taskMaterial = Instantiate(TaskImage.material);
            TaskImage.material = _taskMaterial;
            _targetUI = GetComponentInChildren<TaskTargetUI>();
            GameData.Instance.RegisterTaskManager(this);
            TaskProgressList = GetComponentsInChildren<TaskProgressUI>().ToList();
        }

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            CurrentTaskID = 0;
            _currentCropID = 0;
            _unLockIndex = 0;
            _giftWeight = GameConfig.Instance.GiftWeight;
            RefreshTask();
            SetStatus(TaskStatus.DeActive);
        }

        private void SetFlicker(bool enable)
        {
            // TODO: 闪烁效果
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
                    SetFlicker(false);
                    EnableTrigger(true);
                    GetRewardButton.gameObject.SetActive(false);
                    TaskDescription.SetActive(true);
                    TaskUnlockCropUI.gameObject.SetActive(false);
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
                    TaskUnlockCropUI.gameObject.SetActive(true);
                    GameData.Instance.GameManager.SetPauseGame(true);
                    break;
            }
        }

        private void RefreshTask()
        {
            SetStatus(TaskStatus.Idle);
            // 随机礼物
            if (_unLockIndex >= GameData.Instance.ItemDataManager.CropIDs.Count)
            {
                _currentTask = TaskType.Card;
            }
            else if (_unLockIndex < 3)
            {
                _currentTask = TaskType.Crop;
            }
            else if (GameData.Instance.GameProcessManager.GetUnlockBuildingNum() < 3)
            {
                _currentTask = TaskType.Crop;
            }
            else
            {
                var rnd = Random.value;
                _currentTask = rnd > _giftWeight ? TaskType.Crop : TaskType.Card;
            }

            switch (_currentTask)
            {
                case TaskType.Card:
                    _giftWeight = GameConfig.Instance.GiftWeight;
                    _targetUI.SetTaskType(TaskType.Card);
                    var randomTasks = GetRandomTask();
                    for (int i = 0; i < TaskProgressList.Count; i++)
                    {
                        TaskProgressList[i].gameObject.SetActive(true);
                        TaskProgressList[i].SetTask(randomTasks[i]);
                    }

                    break;
                case TaskType.Crop:
                    // PRD-Alg
                    _giftWeight += GameConfig.Instance.GiftWeight;
                    // 解锁作物
                    _targetUI.SetTaskType(TaskType.Crop);
                    _unLockIndex++;
                    _currentCropID = GameData.Instance.ItemDataManager.CropIDs[_unLockIndex];
                    _targetUI.SetCropImage(_currentCropID);
                    TaskUnlockCropUI.SetCrop(_currentCropID);
                    for (int i = 0; i < TaskProgressList.Count; i++)
                    {
                        if (i < _taskData.TaskDataStructs.Count)
                        {
                            TaskProgressList[i].gameObject.SetActive(true);
                            TaskProgressList[i].SetTask(_taskData.TaskDataStructs[i]);
                        }
                        else
                        {
                            TaskProgressList[i].gameObject.SetActive(false);
                        }
                    }

                    break;
            }

            _targetUI.SetUnlock(ItemUnlockStatus.Locked);


            RefreshProgress();
        }

        private List<TaskDataStruct> GetRandomTask()
        {
            var res = new List<TaskDataStruct>();
            List<int> unlockCrops = GameData.Instance.ItemDataManager.CropIDs.GetRange(0, _unLockIndex).ToList();
            unlockCrops.Shuffle();
            for (int i = 0; i < 3; i++)
            {
                res.Add(new TaskDataStruct()
                {
                    CropID = unlockCrops[i],
                    MaxCount = Random.Range(_unLockIndex * 5, _unLockIndex * 7) // TODO: random num, 根据游戏进度
                });
            }

            return res;
        }

        private void CompleteTask()
        {
            switch (_currentTask)
            {
                case TaskType.Crop:
                    if (CurrentStatus == TaskStatus.Complete)
                    {
                        SetStatus(TaskStatus.Open);
                        GameData.Instance.GameProcessManager.UnlockItem(_currentCropID);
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