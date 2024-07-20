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
        [SerializeField] private GameObject GiftIcon;
        [SerializeField] private GameObject TaskIcon;
        [SerializeField] private GameObject TaskInfo;
        [SerializeField] private GameObject GetGift;
        [SerializeField] private TextMeshProUGUI TaskProgressText;
        [SerializeField] private Image CropImage;
        [SerializeField] private TaskData TaskData;
        [SerializeField] private Button GetCardButton;
        private Material _progressMaterial;
        private RandomCardUI _randomCardUI;
        private static readonly int FlickerFreq = Shader.PropertyToID("_FlickerFreq");
        private int CurrentTaskID { get; set; }
        private int CurrentTaskCount { get; set; }
        private TaskDataStruct CurrentTaskData => TaskData.TaskDataStructs[CurrentTaskID];
        private TaskStatus CurrentStatus { get; set; }

        private enum TaskStatus
        {
            Idle,
            Complete,
            Open,
            Place
        }

        private void Awake()
        {
            GetCardButton = GetComponentInChildren<Button>();
            _randomCardUI = GetComponent<RandomCardUI>();
            _progressMaterial = ProgressImage.material;
            GameData.Instance.RegisterTaskManager(this);
        }

        private void Start()
        {
            CurrentTaskID = 0;
            SetStatus(TaskStatus.Idle);
            Init();
        }

        private void Init()
        {
            RefreshProgress();
            CropImage.sprite = GameData.Instance.ItemDataManager.GetSprite(CurrentTaskData.CropID);
            TaskProgressText.text = $"收集{CurrentTaskData.MaxCount}";
            SetCompleteEnable(true);
        }

        private void SetFlicker(bool enable)
        {
            _progressMaterial.SetFloat(FlickerFreq, enable ? 0.8f : 0);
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
            if (foodID == CurrentTaskData.CropID)
            {
                CurrentTaskCount += 1;
                RefreshProgress();
            }
        }

        private void RefreshProgress()
        {
            switch (CurrentStatus)
            {
                case TaskStatus.Idle:
                    ProgressImage.fillAmount =
                        Mathf.Clamp01((float)CurrentTaskCount / CurrentTaskData.MaxCount);
                    TaskProgressText.text = $"收集{CurrentTaskData.MaxCount - CurrentTaskCount}";
                    if (CurrentTaskCount == CurrentTaskData.MaxCount)
                    {
                        SetStatus(TaskStatus.Complete);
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
                    TaskIcon.SetActive(true);
                    GiftIcon.SetActive(false);
                    TaskInfo.SetActive(true);
                    GetGift.SetActive(false);
                    CurrentTaskCount = 0;
                    RefreshProgress();
                    SetFlicker(false);
                    break;
                case TaskStatus.Complete:
                    TaskIcon.SetActive(false);
                    GiftIcon.SetActive(true);
                    TaskInfo.SetActive(false);
                    GetGift.SetActive(true);
                    SetFlicker(true);
                    break;
                case TaskStatus.Open:
                    _randomCardUI.GetRandomCards();
                    GameData.Instance.GameManager.SetPauseGame(true);
                    break;
            }
        }

        private void RefreshTask()
        {
            CurrentTaskCount = 0;
            CurrentTaskID += 1;
            RefreshProgress();
            CropImage.sprite = GameData.Instance.ItemDataManager.GetSprite(CurrentTaskData.CropID);
            TaskProgressText.text = $"收集{CurrentTaskData.MaxCount}";
        }

        private void CompleteTask()
        {
            if (CurrentStatus == TaskStatus.Complete)
            {
                SetStatus(TaskStatus.Open);
            }
        }

        public void PlaceComplete()
        {
            if (CurrentStatus == TaskStatus.Place)
            {
                RefreshTask();
                GameData.Instance.GameManager.SetPauseGame(false);
                SetStatus(TaskStatus.Idle);
            }
        }

        public void Place()
        {
            if (CurrentStatus == TaskStatus.Open)
            {
                SetStatus(TaskStatus.Place);
            }
        }

        public void SetCompleteEnable(bool enable)
        {
            GetCardButton.interactable = enable;
        }
    }
}