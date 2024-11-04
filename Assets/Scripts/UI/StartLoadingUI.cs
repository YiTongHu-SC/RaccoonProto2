using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class StartLoadingUI : MonoBehaviour
    {
        private MaskUI _maskUI;

        private void Awake()
        {
            _maskUI = GetComponent<MaskUI>();
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised += OnStartLoading;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnEnterLoadingEvent.EventRaised -= OnStartLoading;
        }

        private void OnStartLoading()
        {
            _maskUI.Open();
        }
    }
}