using System;
using Raccoon;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TaskProgressData
    {
        public bool IsActive;
        public long ProgressCount;
        public TaskDataStruct TaskDataStruct;
    }

    public class TaskProgressUI : MonoBehaviour
    {
        [SerializeField] private Image ProgressImage;
        [SerializeField] private TextMeshProUGUI ProgressText;
        [SerializeField] private Image TaskNeedImage;
        [SerializeField] private GameObject TaskCompleteImage;
        public bool IsComplete { get; private set; }
        private long MaxCount { get; set; }
        private long CurrentCount { get; set; }
        private int CropID { get; set; }
        private bool IsActive { get; set; }

        private void Awake()
        {
            ResetTask();
        }

        public void ResetTask()
        {
            IsActive = false;
            CurrentCount = 0;
            IsComplete = true;
            TaskCompleteImage.gameObject.SetActive(false);
            ProgressText.gameObject.SetActive(true);
        }

        public void SetTask(TaskDataStruct taskData)
        {
            ResetTask();
            IsActive = true;
            CropID = taskData.CropID;
            MaxCount = taskData.MaxCount;
            TaskNeedImage.sprite = GameData.Instance.ItemDataManager.GetIconSprite(taskData.CropID);
            ProgressText.text = $"{MaxCount - CurrentCount}";
            IsComplete = false;
        }

        public void UpdateProgress(int cropId, long foodNum)
        {
            if (cropId != CropID) return;
            CurrentCount += foodNum;
            if (CurrentCount > MaxCount)
            {
                CurrentCount = MaxCount;
            }

            RefreshTask();
        }

        public void RefreshTask()
        {
            if (!IsActive) return;
            IsComplete = MaxCount == CurrentCount;
            if (IsComplete)
            {
                TaskCompleteImage.gameObject.SetActive(true);
                ProgressText.gameObject.SetActive(false);
            }

            Debug.Assert(MaxCount > 0, "任务量必须大于0");
            ProgressImage.fillAmount =
                Mathf.Clamp01((float)CurrentCount / MaxCount);
            ProgressText.text = $"{MaxCount - CurrentCount}";
        }

        public TaskProgressData GetTaskProgressData()
        {
            var taskProgressData = new TaskProgressData()
            {
                IsActive = IsActive,
                ProgressCount = CurrentCount,
                TaskDataStruct = new TaskDataStruct()
                {
                    CropID = CropID,
                    MaxCount = MaxCount
                }
            };
            return taskProgressData;
        }

        public void LoadTaskProgressData(TaskProgressData taskProgressData)
        {
            gameObject.SetActive(taskProgressData.IsActive);
            ResetTask();
            if (taskProgressData.IsActive)
            {
                SetTask(taskProgressData.TaskDataStruct);
                CurrentCount = taskProgressData.ProgressCount;
                RefreshTask();
            }
        }
    }
}