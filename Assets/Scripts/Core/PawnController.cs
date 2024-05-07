using System;
using UnityEngine;

namespace Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PawnController : MonoBehaviour
    {
        public Rigidbody2D Rigidbody { get; set; }
        public Vector2 Movement { get; set; }

        private void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        public void Init()
        {
        }

        public void Tick(float deltaTime)
        {
            var pos = Rigidbody.position + deltaTime * Movement;
            Rigidbody.MovePosition(pos);
        }
    }
}