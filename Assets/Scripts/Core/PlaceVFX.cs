using System;
using Lean.Pool;
using UnityEngine;
using UnityEngine.VFX;

namespace Raccoon.Core
{
    public class PlaceVFX : MonoBehaviour, IPoolable
    {
        [SerializeField] private bool IsLoop = false;
        [SerializeField] private float LifeTime = 2f;
        private VisualEffect _visualEffect;
        private float Timer { get; set; }
        private bool IsAlive { get; set; }

        private void Awake()
        {
            _visualEffect = GetComponentInChildren<VisualEffect>();
        }

        private void Start()
        {
            _visualEffect.resetSeedOnPlay = true;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            Timer = 0;
            _visualEffect.Play();
        }

        public void OnDespawn()
        {
            IsAlive = false;
        }

        private void FixedUpdate()
        {
            if (IsLoop) return;
            Timer += Time.fixedDeltaTime;
            if (Timer > LifeTime)
            {
                LeanPool.Despawn(this);
            }
        }

        public void KillSelf()
        {
            if (!IsAlive) return;
            LeanPool.Despawn(this);
        }
    }
}