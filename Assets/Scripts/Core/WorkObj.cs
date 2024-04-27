using System;
using Lean.Pool;
using Raccoon;
using UnityEngine;

namespace Core
{
    [RequireComponent(typeof(Loot))]
    public class WorkObj : MonoBehaviour, IPoolable
    {
        private Loot _loot;
        public bool IsWorkAble { get; private set; }

        private void Awake()
        {
            _loot = GetComponent<Loot>();
        }

        private void Start()
        {
            IsWorkAble = true;
        }

        public void Perform()
        {
            _loot.SpawnItems();
        }

        public void OnSpawn()
        {
            IsWorkAble = true;
        }

        public void OnDespawn()
        {
        }
    }
}