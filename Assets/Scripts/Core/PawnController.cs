using System;
using UnityEngine;

namespace Matrix
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PawnController : MonoBehaviour
    {
        // public Vector2 Velocity;
        // public Vector2 VelocityLastFrame;
        // public float Speed;
        public bool Grounded { get; set; }

        public Vector2 CurrentMovement { get; private set; }

        // public Vector2 CurrentDirection;
        public float Friction;
        public Vector2 AddedForce { get; set; }
        private bool _groundedLastFrame;
        private Rigidbody2D _rigidBody;
        private BoxCollider2D _boxCollider;
        private Collider2D _groundedTest;
        public bool JustGotGrounded { get; set; }
        public LayerMask GroundLayerMask;

        private void Awake()
        {
            // CurrentDirection = transform.forward;
            _rigidBody = GetComponent<Rigidbody2D>();
            _boxCollider = GetComponent<BoxCollider2D>();
        }

        private void Update()
        {
            CheckIfGrounded();
            DetermineDirection();
        }

        private void CheckIfGrounded()
        {
            var boxCenter = (Vector2)_boxCollider.transform.position + _boxCollider.offset;
            _groundedTest = Physics2D.OverlapPoint(boxCenter, GroundLayerMask);
            Grounded = (_groundedTest != null);
            JustGotGrounded = (!_groundedLastFrame && Grounded);
            _groundedLastFrame = Grounded;
        }


        private void DetermineDirection()
        {
        }

        private void FixedUpdate()
        {
            CurrentMovement = Vector2.MoveTowards(CurrentMovement, Vector2.zero, Time.fixedDeltaTime * Friction);
            var newPos = _rigidBody.position + (CurrentMovement + AddedForce) * Time.fixedDeltaTime;
            _rigidBody.MovePosition(newPos);
        }

        public void SetMovement(Vector2 movement)
        {
            CurrentMovement = movement;
        }

        public void SetPosition(Vector2 position)
        {
            _rigidBody.MovePosition(position);
        }
    }
}