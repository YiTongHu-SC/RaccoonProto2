using System;
using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{
    public class Cloud : MonoBehaviour, IPoolable
    {
        private float _speed;
        private MaterialAutoSetUp _materialAutoSetUp;

        public float Alpha
        {
            get => _materialAutoSetUp.AlphaVal;
            set => _materialAutoSetUp.SetAlpha(value);
        }

        private void Awake()
        {
            _materialAutoSetUp = GetComponent<MaterialAutoSetUp>();
        }

        public void OnSpawn()
        {
            _materialAutoSetUp.SetAlpha(0.2f);
        }

        public void OnDespawn()
        {
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public void SetSpeed(float speed)
        {
            _speed = speed;
        }

        public void Tick(float deltaTime)
        {
            transform.position += _speed * deltaTime * Vector3.right;
        }
    }
}