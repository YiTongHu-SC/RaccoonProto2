using System;
using Lean.Pool;
using UnityEngine;

namespace Core
{
    public class EnergyComponent : MonoBehaviour, IPoolable
    {
        public int MaxEnergy;
        public int CurrentEnergy { get; private set; }

        private void Awake()
        {
        }

        private void Start()
        {
            CurrentEnergy = 0;
        }

        public void AddEnergy(int e)
        {
            CurrentEnergy -= e;
            CurrentEnergy = Mathf.Clamp(CurrentEnergy, 0, MaxEnergy);
        }

        public void OnSpawn()
        {
            CurrentEnergy = 0;
        }

        public void OnDespawn()
        {
        }
    }
}