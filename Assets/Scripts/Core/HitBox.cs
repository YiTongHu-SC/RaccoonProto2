using System;
using UnityEngine;

namespace Raccoon.Core
{
    public class HitBox : MonoBehaviour
    {
        private BoxCollider2D _collider;
        public Pawn Owner { get; private set; }

        private void Awake()
        {
            Owner = GetComponentInParent<Pawn>();
            _collider = GetComponent<BoxCollider2D>();
        }

        private void OnEnable()
        {
            OpenHitBox();
        }

        private void OnDisable()
        {
            CLoseHitBox();
        }

        public void OnTriggerHitBox(Pawn origin)
        {
            Owner.OnTriggerPawn(origin);
        }

        public void CLoseHitBox()
        {
            _collider.enabled = false;
        }

        public void OpenHitBox()
        {
            _collider.enabled = true;
        }
    }
}