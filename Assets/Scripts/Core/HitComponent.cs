using System;
using Core;
using Lean.Pool;
using Matrix;
using UnityEngine;

namespace Raccoon
{
    [RequireComponent(typeof(HealthComponent))]
    public class HitComponent : MonoBehaviour, IPoolable
    {
        [SerializeField] private bool LootOutOnHit;
        [SerializeField] private float InvincibleDuration = 0.2f;
        [SerializeField] private bool LootOutOnDeath;

        public AbstractPawn Owner { get; set; }
        private PawnController _controller;
        private Loot _lootObject;
        private BoxCollider2D _hitbox;
        private HealthComponent _health;

        private float _timer;
        private bool _onInvincible;

        private void Awake()
        {
            _hitbox = GetComponent<BoxCollider2D>();
            _health = GetComponent<HealthComponent>();
            _controller = GetComponent<PawnController>();
            Owner = GetComponent<AbstractPawn>();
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
            _onInvincible = true;
            _health.AddHealth(-damage);
            if (_controller)
            {
                var hitDir = (Vector2)_hitbox.bounds.center - hitPosition;
                _controller.AddForce(5 * hitDir);
            }

            if (LootOutOnHit && _lootObject)
            {
                _lootObject.SpawnItems();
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