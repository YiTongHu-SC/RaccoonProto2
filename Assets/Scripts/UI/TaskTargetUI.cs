using System;
using Raccoon;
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
        private Material _cropMat;
        private Material _cardMat;
        private static readonly int IsActive = Animator.StringToHash("IsActive");
        private static readonly int Color1 = Shader.PropertyToID("_Color");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            _cropMat = Instantiate(Crop.material);
            _cardMat = Instantiate(Card.material);
            Crop.material = _cropMat;
            Card.material = _cardMat;
        }

        public void SetActive(bool active)
        {
            _animator.SetBool(IsActive, active);
        }

        private void SetTaskType(TaskType taskType)
        {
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

        public void SetUnlock(ItemUnlockStatus unlockStatus)
        {
            _cropMat.SetColor(Color1, unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
            _cardMat.SetColor(Color1, unlockStatus == ItemUnlockStatus.Unlock ? Color.white : UnlockColor);
        }

        public void SetTarget(CompTaskDataStruct currentTaskData)
        {
            SetTaskType(currentTaskData.TaskType);
            switch (currentTaskData.TaskType)
            {
                case TaskType.Crop:
                    Crop.sprite = GameData.Instance.ItemDataManager.GetSprite(currentTaskData.UnLockCrop);
                    break;
                case TaskType.Card:
                    break;
            }
        }
    }
}