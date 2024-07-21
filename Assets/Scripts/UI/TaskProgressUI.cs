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
        public int MaxCount { get; private set; }
        public bool IsComplete { get; private set; }
        public int Current { get; private set; }
        private TaskManager Owner { get; set; }
        private int CropID { get; set; }

        private void Start()
        {
            ResetTask();
        }

        public void SetOwner(TaskManager owner)
        {
            Owner = owner;
        }

        private void ResetTask()
        {
            Current = 0;
            IsComplete = true;
        }

        public void SetTask(TaskDataStruct taskData)
        {
            ResetTask();
            CropID = taskData.CropID;
            MaxCount = taskData.MaxCount;
            TaskNeedImage.sprite = GameData.Instance.ItemDataManager.GetSprite(taskData.CropID);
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
            if (IsComplete) return;
            Debug.Assert(MaxCount > 0, "任务量必须大于0");
            ProgressImage.fillAmount =
                Mathf.Clamp01((float)Current / MaxCount);
            ProgressText.text = $"{MaxCount - Current}";
            IsComplete = MaxCount == Current;
        }
    }
}