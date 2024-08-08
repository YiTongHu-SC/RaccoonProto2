using System;
using UnityEngine;

namespace Raccoon.Core
{
    public class HitBox : MonoBehaviour
    {
        public Pawn Owner { get; private set; }

        private void Awake()
        {
            Owner = GetComponentInParent<Pawn>();
        }

        public void OnTriggerHitBox()
        {
            Owner.OnTriggerPawn();
        }
    }
}