using System;
using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlaceVFX : MonoBehaviour, IPoolable
    {
        [SerializeField] private float LifeTime = 2f;

        private float Timer { get; set; }

        public void OnSpawn()
        {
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