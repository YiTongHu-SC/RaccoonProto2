using System;
using Lean.Pool;
using Matrix;
using UnityEngine;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public class Item : MonoBehaviour, IPoolable
    {
        public PawnController Controller { get; private set; }
        [SerializeField] private float LifeTime = 3;
        private bool _isAlive;
        private float _timer;

        private void Awake()
        {
            Controller = GetComponent<PawnController>();
        }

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