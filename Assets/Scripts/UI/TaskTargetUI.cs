using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TaskTargetUI : MonoBehaviour
    {
        [SerializeField] private Image Crop;
        [SerializeField] private Image Card;
        [SerializeField] private Color UnlockColor;
        private Animator _animator;
        private static readonly int IsActive = Animator.StringToHash("IsActive");
        private TaskType _taskType;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void SetActive(bool active)
        {
            _animator.SetBool(IsActive, active);
        }

        public void SetTaskType(TaskType taskType)
        {
            _taskType = taskType;
            switch (taskType)
            {
                case TaskType.Crop:
                    Crop.gameObject.SetActive(true);
                    Card.gameObject.SetActive(false);
                    break;
                case TaskType.Card:
                    Crop.gameObject.SetActive(false);
                    Card.gameObject.SetActive(true);
                    break;
            }
        }

        public void SetCropImage(int cropID)
        {
            if (_taskType == TaskType.Crop)
            {
                Crop.sprite = GameData.Instance.ItemDataManager.GetIconSprite(cropID);
            }
        }
    }
}