using System;
using System.Collections.Generic;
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
        public LayerMask ObstacleMask;

        private void Awake()
        {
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
            var move = (CurrentMovement + AddedForce) * Time.fixedDeltaTime;
            // 射线检测障碍物
            var center = (Vector2)_boxCollider.transform.position + _boxCollider.offset;
            var horizontal = _boxCollider.size.x / 2;
            var vertical = _boxCollider.size.y / 2;
            var pos = center + move;
            // right
            var hitRight = new List<RaycastHit2D>(3)
            {
                Physics2D.Raycast(pos, Vector2.right, horizontal, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * vertical * Vector2.down, Vector2.right, horizontal, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * vertical * Vector2.up, Vector2.right, horizontal, ObstacleMask)
            };
            // left
            var hitLeft = new List<RaycastHit2D>(3)
            {
                Physics2D.Raycast(pos, Vector2.left, horizontal, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * vertical * Vector2.down, Vector2.left, horizontal, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * vertical * Vector2.up, Vector2.left, horizontal, ObstacleMask)
            };
            // up
            var hitUp = new List<RaycastHit2D>(3)
            {
                Physics2D.Raycast(pos, Vector2.up, vertical, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.left, Vector2.up, vertical, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.right, Vector2.up, vertical, ObstacleMask)
            };
            // down
            var hitDown = new List<RaycastHit2D>(3)
            {
                Physics2D.Raycast(pos, Vector2.down, vertical, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.left, Vector2.down, vertical, ObstacleMask),
                Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.right, Vector2.down, vertical, ObstacleMask)
            };
            // move
            var rightDistance = horizontal;
            var isHitRight = false;
            foreach (var hit in hitRight)
            {
                if (hit.collider)
                {
                    rightDistance = Mathf.Min(rightDistance, hit.distance);
                    isHitRight = true;
                }
            }

            var leftDistance = horizontal;
            var isHitLeft = false;
            foreach (var hit in hitLeft)
            {
                if (hit.collider)
                {
                    leftDistance = Mathf.Min(leftDistance, hit.distance);
                    isHitLeft = true;
                }
            }

            var upDistance = vertical;
            var isHitUp = false;
            foreach (var hit in hitUp)
            {
                if (hit.collider)
                {
                    upDistance = Mathf.Min(upDistance, hit.distance);
                    isHitUp = true;
                }
            }

            var downDistance = vertical;
            var isHitDown = false;
            foreach (var hit in hitDown)
            {
                if (hit.collider)
                {
                    downDistance = Mathf.Min(downDistance, hit.distance);
                    isHitDown = true;
                }
            }

            var newMovement = CurrentMovement;
            if (isHitRight)
            {
                newMovement.x = -CurrentMovement.x;
            }

            if (isHitLeft)
            {
                newMovement.x = -CurrentMovement.x;
            }

            if (isHitUp)
            {
                newMovement.y = -CurrentMovement.y;
            }

            if (isHitDown)
            {
                newMovement.y = -CurrentMovement.y;
            }

            SetMovement(newMovement);
            var newPos = _rigidBody.position + move + (horizontal - rightDistance) * Vector2.left
                         + (horizontal - leftDistance) * Vector2.right
                         + (vertical - upDistance) * Vector2.down
                         + (vertical - downDistance) * Vector2.up;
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