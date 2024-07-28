using System;
using DG.Tweening;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class MaskController : MonoBehaviour
    {
        [SerializeField] private Transform MaskT;
        [SerializeField] private float MaxSize;
        [SerializeField] private float MinSize;
        private float _duration;

        private float Timer { get; set; }
        private bool IsActive { get; set; }

        private void Start()
        {
            _duration = 0.5f * GameData.Instance.GameManager.StartDayDelay;
            MaskT.localScale = MaxSize * Vector3.one;
        }

        private void OpenMask()
        {
            IsActive = true;
            Timer = 0;
            MaskT.DOScale(MinSize, _duration);
        }

        private void Update()
        {
            if (IsActive)
            {
                Timer += Time.deltaTime;
                if (Timer > _duration)
                {
                    CloseMask();
                }
            }
        }

        private void CloseMask()
        {
            IsActive = false;
            MaskT.DOScale(MaxSize, _duration);
        }

        private void OnEnable()
        {
            GameEvent.Instance.DayEndEvent.EventRaised += OpenMask;
        }

        private void OnDisable()
        {
            GameEvent.Instance.DayEndEvent.EventRaised -= OpenMask;
        }
    }
}