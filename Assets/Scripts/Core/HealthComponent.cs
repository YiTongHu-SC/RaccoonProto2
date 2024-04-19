using System;
using Lean.Pool;
using Raccoon.Singletons;
using UI;
using UnityEngine;
using UnityEngine.Events;

namespace Core
{
    public class HealthComponent : MonoBehaviour
    {
        public bool ShowHealthBar;
        public int MaxHealth;
        public int CurrentHealth;
        private HealthBarComponent _healthBar;
        private bool _onShowHealthBar;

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
            _onShowHealthBar = false;
        }

        public void AddHealth(int val)
        {
            CurrentHealth += val;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

            if (val < 0)
            {
                // GetDamage
                if (ShowHealthBar)
                {
                    if (!_onShowHealthBar)
                    {
                        _onShowHealthBar = true;
                        _healthBar = LeanPool.Spawn(GameData.Instance.HealthBar, GameData.Instance.HealthBarSocket);
                        _healthBar.Init(this.transform);
                        RegisterDamageEvent(_healthBar.OnUpdateHealth);
                        RegisterDeathEvent(_healthBar.Disappear);
                        _healthBar.DoSomeOnDisappear(() =>
                        {
                            DeregisterDamageEvent(_healthBar.OnUpdateHealth);
                            DeregisterDeathEvent(_healthBar.Disappear);
                            _onShowHealthBar = false;
                        });
                    }
                    else
                    {
                        _healthBar.Trigger();
                    }
                }
            }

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