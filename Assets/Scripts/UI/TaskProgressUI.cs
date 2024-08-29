using System;
using Raccoon;
using Raccoon.Core;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TaskProgressUI : MonoBehaviour
    {
        [SerializeField] private Image ProgressImage;
        [SerializeField] private TextMeshProUGUI ProgressText;
        [SerializeField] private Image TaskNeedImage;
        [SerializeField] private GameObject TaskCompleteImage;
        public bool IsComplete { get; private set; }
        private int MaxCount { get; set; }
        private int Current { get; set; }
        private int CropID { get; set; }
        private bool IsActive { get; set; }

        private void Awake()
        {
            ResetTask();
        }

        private void ResetTask()
        {
            IsActive = false;
            Current = 0;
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
            ProgressText.text = $"{MaxCount - Current}";
            IsComplete = false;
        }

        public void UpdateProgress(int crop)
        {
            if (crop != CropID) return;
            Current++;
            Current = Mathf.Clamp(Current, 0, MaxCount);
            RefreshTask();
        }

        public void RefreshTask()
        {
            if (!IsActive) return;
            IsComplete = MaxCount == Current;
            if (IsComplete)
            {
                TaskCompleteImage.gameObject.SetActive(true);
                ProgressText.gameObject.SetActive(false);
            }

            Debug.Assert(MaxCount > 0, "任务量必须大于0");
            ProgressImage.fillAmount =
                Mathf.Clamp01((float)Current / MaxCount);
            ProgressText.text = $"{MaxCount - Current}";
        }
    }
}