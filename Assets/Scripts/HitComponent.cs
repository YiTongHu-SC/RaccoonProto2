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

        private float _timer;
        private bool _onInvincible;

        private void Start()
        {
            _timer = 0;
        }

        public void OnHit()
        {
            if (_onInvincible) return;
            if (LootOutOnHit)
            {
                LootObject.SpawnItems();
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