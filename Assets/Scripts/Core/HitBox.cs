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
        private AbstractPawn _owner;

        private void Awake()
        {
            _box = GetComponent<BoxCollider2D>();
            _owner = GetComponentInParent<AbstractPawn>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out HitComponent hitComponent))
            {
                if (_owner.Group != hitComponent.Owner.Group)
                {
                    hitComponent.OnHit(Damage, _owner.Position);
                }
            }
        }
    }
}