using System;
using Lean.Pool;
using UnityEngine;

namespace Raccoon
{
    public class Item : MonoBehaviour, IPoolable
    {
        [SerializeField] private float LifeTime = 3;
        private bool _isAlive;
        private float _timer;

        private void Start()
        {
            _timer = 0;
            _isAlive = true;
        }

        public void OnSpawn()
        {
            _timer = 0;
            _isAlive = true;
        }

        public void OnDespawn()
        {
        }

        private void FixedUpdate()
        {
            if (!_isAlive) return;
            _timer += Time.fixedDeltaTime;
            if (_timer > LifeTime)
            {
                _isAlive = false;
                LeanPool.Despawn(this);
            }
        }
    }
}