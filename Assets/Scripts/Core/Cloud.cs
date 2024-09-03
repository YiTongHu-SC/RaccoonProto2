using System;
using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{
    public class Cloud : MonoBehaviour, IPoolable
    {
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
    }
}