using System;
using Core;
using Lean.Pool;
using UnityEngine;

namespace Raccoon
{
    [RequireComponent(typeof(HealthComponent))]
    public class HitComponent : MonoBehaviour, IPoolable
    {
        [SerializeField] private bool LootOutOnHit;
        [SerializeField] private float InvincibleDuration = 0.2f;
        [SerializeField] private bool LootOutOnDeath;

        private Loot _lootObject;
        private BoxCollider2D _hitbox;
        private HealthComponent _health;

        private float _timer;
        private bool _onInvincible;

        private void Awake()
        {
            _hitbox = GetComponent<BoxCollider2D>();
            _health = GetComponent<HealthComponent>();
            TryGetComponent<Loot>(out _lootObject);
        }

        private void OnEnable()
        {
            if (LootOutOnDeath)
            {
                _health.RegisterDeathEvent(LootOnDeath);
            }
        }

        private void OnDisable()
        {
            if (LootOutOnDeath)
            {
                _health.DeregisterDeathEvent(LootOnDeath);
            }
        }

        private void Start()
        {
            _timer = 0;
        }

        private void LootOnDeath()
        {
            _lootObject.SpawnItems();
        }

        public void OnHit(int damage, Vector2 hitPosition)
        {
            if (_onInvincible) return;
            _health.AddHealth(-damage);
            if (LootOutOnHit && _lootObject)
            {
                // Vector2 dir = (Vector2)_hitbox.transform.position + _hitbox.offset - hitPosition;
                _lootObject.SpawnItems();
                _onInvincible = true;
            }
        }

        private void FixedUpdate()
        {
            if (_onInvincible)
            {
                _timer += Time.fixedDeltaTime;
                if (_timer > InvincibleDuration)
                {
                    _timer = 0;
                    _onInvincible = false;
                }
            }
        }

        public void OnSpawn()
        {
            _health.Init();
        }

        public void OnDespawn()
        {
        }
    }
}