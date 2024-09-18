using System;
using Lean.Pool;
using UnityEngine;
using UnityEngine.VFX;

namespace Raccoon.Core
{
    public class PlaceVFX : MonoBehaviour, IPoolable
    {
        public bool IsLoop;
        [HideInInspector] public float LifeTime = 2f;
        protected VisualEffect VisualEffect;
        private float Timer { get; set; }
        private bool IsAlive { get; set; }

        private void Awake()
        {
            VisualEffect = GetComponentInChildren<VisualEffect>();
        }

        private void Start()
        {
            VisualEffect.resetSeedOnPlay = true;
        }

        public void OnSpawn()
        {
            IsAlive = true;
            Timer = 0;
            VisualEffect.Play();
            Init();
        }

        protected virtual void Init()
        {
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