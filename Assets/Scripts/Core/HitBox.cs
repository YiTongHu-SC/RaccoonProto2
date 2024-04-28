using System;
using Raccoon;
using Unity.VisualScripting;
using UnityEngine;

namespace Core
{
    public class HitBox : MonoBehaviour
    {
        public int Damage;
        private BoxCollider2D _box;
        private Pawn _owner;

        private void Awake()
        {
            _box = GetComponent<BoxCollider2D>();
            _owner = GetComponentInParent<Pawn>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out HitComponent hitComponent))
            {
                hitComponent.OnHit(Damage, _owner.Position);
            }
        }
    }
}