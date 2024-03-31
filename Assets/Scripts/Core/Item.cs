using System;
using Lean.Pool;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public class Item : MonoBehaviour, IPoolable
    {
        [SerializeField] private float LifeTime = 3;
        [SerializeField] private bool AddCoinsOnDespawn;
        [SerializeField] private int Coins;
        public PawnController Controller { get; private set; }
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
            if (AddCoinsOnDespawn)
            {
                GameData.Instance.AddCoins(Coins);
            }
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