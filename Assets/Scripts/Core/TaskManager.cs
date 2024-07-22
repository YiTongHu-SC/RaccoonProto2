using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Raccoon.Core
{
    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private GameObject TaskDescription;
        [SerializeField] private GameObject GiftIcon;
        [SerializeField] private GameObject TaskIcon;
        [SerializeField] private GameObject Reward;
        [SerializeField] private GameObject RewardMask;
        [SerializeField] private TaskData TaskData;
        [SerializeField] private Button GetCardButton;
        [SerializeField] private Image TaskImage;
        [SerializeField] private Image UnlockImage;
        [SerializeField] private Image RewardImage;
        [SerializeField] private Color UnlockColor;
        private Material _taskMaterial;
        private Material _unlockMaterial;
        private static readonly int FlickerFreq = Shader.PropertyToID("_FlickerFreq");
        private static readonly int GhostBlend = Shader.PropertyToID("_GhostBlend");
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
            _unlockMaterial = Instantiate(UnlockImage.material);
            TaskImage.material = _taskMaterial;
            UnlockImage.material = _unlockMaterial;
            GameData.Instance.RegisterTaskManager(this);
            TaskProgressList = GetComponentsInChildren<TaskProgressUI>().ToList();
        }

        private void Start()
        {
            CurrentTaskID = 0;
            SetStatus(TaskStatus.Idle);
            RefreshTask();
        }

        private void SetFlicker(bool enable)
        {
            _taskMaterial.SetFloat(FlickerFreq, enable ? 0.8f : 0);
        }

        private void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            _unlockMaterial.SetColor(Color1,
                unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
        }

        private void OnEnable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised += GetFood;
            GetCardButton.onClick.AddListener(CompleteTask);
        }

        private void OnDisable()
        {
            GameEvent.Instance.GetFoodEvent.EventRaised -= GetFood;
            GetCardButton.onClick.RemoveListener(CompleteTask);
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
                    TaskIcon.SetActive(false);
                    GiftIcon.SetActive(true);
                    // RefreshProgress();
                    SetFlicker(false);
                    SetCompleteEnable(true);
                    GetCardButton.gameObject.SetActive(false);
                    TaskDescription.SetActive(true);
                    Reward.SetActive(false);
                    RewardMask.SetActive(false);
                    GameData.Instance.GameManager.SetPauseGame(false);
                    SetUnlock(ItemUnlockStatus.Locked);
                    break;
                case TaskStatus.Complete:
                    // TaskIcon.SetActive(false);
                    // GiftIcon.SetActive(true);
                    SetFlicker(true);
                    GetCardButton.gameObject.SetActive(true);
                    TaskDescription.SetActive(false);
                    SetUnlock(ItemUnlockStatus.Unlock);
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

            UnlockImage.sprite = GameData.Instance.ItemDataManager.GetSprite(CurrentTaskData.UnLockCrop);
            RewardImage.sprite = GameData.Instance.ItemDataManager.GetSprite(CurrentTaskData.UnLockCrop);
            RefreshProgress();
        }

        private void CompleteTask()
        {
            if (CurrentStatus == TaskStatus.Complete)
            {
                SetStatus(TaskStatus.Open);
                GameData.Instance.GameProcessManager.UnlockItem(CurrentTaskData.UnLockCrop);
            }
        }

        public void ConfirmReward()
        {
            if (CurrentStatus == TaskStatus.Open)
            {
                CurrentTaskID += 1;
                SetStatus(TaskStatus.Idle);
                RefreshTask();
            }
        }

        public void SetCompleteEnable(bool enable)
        {
            GetCardButton.interactable = enable;
        }
    }
}