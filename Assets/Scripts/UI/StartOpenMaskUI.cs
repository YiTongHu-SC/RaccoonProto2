using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class StartOpenMaskUI : MonoBehaviour
    {
        private MaskUI _maskUI;

        private void Awake()
        {
            _maskUI = GetComponent<MaskUI>();
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameStartEvent.EventRaised += OnStartPlay;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameStartEvent.EventRaised -= OnStartPlay;
        }

        private void OnStartPlay()
        {
            _maskUI.Close();
        }
    }
}