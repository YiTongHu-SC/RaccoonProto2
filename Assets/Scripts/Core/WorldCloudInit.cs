using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorldCloudInit : MonoBehaviour
    {
        private List<Cloud> _clouds;

        private void Awake()
        {
            _clouds = GetComponentsInChildren<Cloud>().ToList();
        }

        private void CloudInitStart()
        {
            foreach (var cloud in _clouds)
            {
                cloud.Alpha = 0.8f;
                DOTween.To(
                    () => cloud.Alpha,
                    (val) => cloud.Alpha = val,
                    0,
                    GameConfig.Instance.EnterPlayDuration);
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.GameStartEvent.EventRaised += CloudInitStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.GameStartEvent.EventRaised -= CloudInitStart;
        }
    }
}