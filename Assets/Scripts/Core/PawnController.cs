using System;
using UnityEngine;

namespace Raccoon.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PawnController : MonoBehaviour
    {
        public Rigidbody2D Rigidbody { get; set; }
        public Vector2 Movement { get; set; }
        public Vector2 Position => transform.position;

        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        public void Init()
        {
        }

        public void FixedTick(float deltaTime)
        {
            var pos = Rigidbody.position + deltaTime * Movement;
            Rigidbody.MovePosition(pos);
        }
    }
}