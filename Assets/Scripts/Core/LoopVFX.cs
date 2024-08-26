using System;
using UnityEngine;
using UnityEngine.VFX;

namespace Raccoon.Core
{
    public class LoopVFX : MonoBehaviour
    {
        [SerializeField] private VisualEffect VisualEffect;
        private bool IsEnable { get; set; }

        private void Start()
        {
            VisualEffect.resetSeedOnPlay = true;
            IsEnable = false;
            VisualEffect.Stop();
        }

        public void Play()
        {
            if (IsEnable) return;
            IsEnable = true;
            VisualEffect.Play();
        }

        public void Stop()
        {
            if (!IsEnable) return;
            IsEnable = false;
            VisualEffect.Stop();
        }

        private void OnDisable()
        {
            Stop();
        }
    }
}