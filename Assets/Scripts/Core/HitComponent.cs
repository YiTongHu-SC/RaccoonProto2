using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Raccoon
{
    public class HitComponent : MonoBehaviour
    {
        [SerializeField] private bool LootOutOnHit;
        [SerializeField] private Loot LootObject;
        [SerializeField] private float InvincibleDuration = 0.2f;
        private BoxCollider2D _hitbox;

        private float _timer;
        private bool _onInvincible;

        private void Awake()
        {
            _hitbox = GetComponent<BoxCollider2D>();
        }

        private void Start()
        {
            _timer = 0;
        }

        public void OnHit(Vector2 hitPosition)
        {
            if (_onInvincible) return;
            if (LootOutOnHit)
            {
                Vector2 dir = (Vector2)_hitbox.transform.position + _hitbox.offset - hitPosition;
                LootObject.SpawnItems(dir);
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
    }
}