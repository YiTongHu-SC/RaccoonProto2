using System;
using Lean.Pool;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Events;

namespace Core
{
    public class HealthComponent : MonoBehaviour
    {
        public int MaxHealth;
        public int CurrentHealth;

        public delegate void DeathDelegate();

        public delegate void HealthDelegate(float val);

        public HealthDelegate OnHealthUpdate;
        public DeathDelegate OnDeath;

        private void Awake()
        {
            CurrentHealth = MaxHealth;
        }

        public void Init()
        {
        }

        public void AddHealth(int val)
        {
            CurrentHealth += val;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
            OnHealthUpdate?.Invoke((float)CurrentHealth / MaxHealth);
            if (CurrentHealth == 0)
            {
                OnDeath?.Invoke();
                LeanPool.Despawn(this.gameObject);
            }
        }

        public void RegisterDamageEvent(HealthDelegate callback)
        {
            OnHealthUpdate += callback;
        }

        public void DeregisterDamageEvent(HealthDelegate callback)
        {
            OnHealthUpdate -= callback;
        }

        public void RegisterDeathEvent(DeathDelegate callback)
        {
            OnDeath += callback;
        }

        public void DeregisterDeathEvent(DeathDelegate callback)
        {
            OnDeath -= callback;
        }
    }
}