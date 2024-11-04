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
        [SerializeField] private List<Cloud> Clouds;

        private void Start()
        {
            foreach (var cloud in Clouds)
            {
                cloud.gameObject.SetActive(true);
            }
        }

        private void CloudInitStart()
        {
            foreach (var cloud in Clouds)
            {
                cloud.Alpha = 1f;
                DOTween.To(
                    () => cloud.Alpha,
                    (val) => cloud.Alpha = val,
                    0,
                    GameConfig.Instance.EnterPlayDuration);
            }
        }

        private void OnEnable()
        {
            GameEvent.Instance.OnPlayStartEvent.EventRaised += CloudInitStart;
        }

        private void OnDisable()
        {
            GameEvent.Instance.OnPlayStartEvent.EventRaised -= CloudInitStart;
        }
    }
}