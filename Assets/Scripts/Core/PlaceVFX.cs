using System;
using Lean.Pool;
using UnityEngine;
using UnityEngine.VFX;

namespace Raccoon.Core
{
    public class PlaceVFX : MonoBehaviour, IPoolable
    {
        [SerializeField] private float LifeTime = 2f;
        private VisualEffect _visualEffect;
        private float Timer { get; set; }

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
            Timer = 0;
            _visualEffect.Play();
        }

        public void OnDespawn()
        {
        }

        private void FixedUpdate()
        {
            Timer += Time.fixedDeltaTime;
            if (Timer > LifeTime)
            {
                LeanPool.Despawn(this);
            }
        }
    }
}