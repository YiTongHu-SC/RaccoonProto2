using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using IPoolable = Lean.Pool.IPoolable;

namespace Matrix
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PawnController : MonoBehaviour, IPoolable
    {
        public bool RotatePresentation = false;
        [SerializeField] private Transform ShowTrans;
        public LayerMask GroundLayer;
        public LayerMask ObstacleLayer;
        public float Friction;
        public float RotateFriction;
        public bool Grounded { get; set; }
        public Vector2 CurrentMovement { get; private set; }
        public float CurrentRotate { get; private set; }
        public Vector2 AddedForce { get; set; }
        public BoxCollider2D Box { get; private set; }
        public bool JustGotGrounded { get; set; }
        public Vector2 Position { get; set; }

        private bool _groundedLastFrame;
        private Rigidbody2D _rigidBody;
        private Collider2D _groundedTest;
        private ContactFilter2D _filter;
        private bool _isActive;

        private void Awake()
        {
            _rigidBody = GetComponent<Rigidbody2D>();
            Box = GetComponent<BoxCollider2D>();
        }

        private void Update()
        {
            CheckIfGrounded();
            UpdateShow();
        }

        private void UpdateShow()
        {
            if (RotatePresentation)
            {
                if (Grounded)
                {
                    CurrentRotate = Mathf.MoveTowards(CurrentRotate, 0, RotateFriction * Time.fixedDeltaTime);
                }

                var angle = CurrentRotate * Time.deltaTime;
                ShowTrans.Rotate(Vector3.forward, angle);
            }
        }

        private void CheckIfGrounded()
        {
            var boxCenter = (Vector2)Box.transform.position + Box.offset;
            _groundedTest = Physics2D.OverlapPoint(boxCenter, GroundLayer);
            Grounded = (_groundedTest != null);
            JustGotGrounded = (!_groundedLastFrame && Grounded);
            _groundedLastFrame = Grounded;
        }

        private void Start()
        {
            _filter = new ContactFilter2D
            {
                useNormalAngle = true,
                useLayerMask = true,
                useTriggers = true
            };

            _filter.layerMask = ObstacleLayer;
            _isActive = true;
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            Box = GetComponent<BoxCollider2D>();
            var center = (Vector2)Box.transform.position + Box.offset;
            var horizontal = Box.size.x / 2;
            var vertical = Box.size.y / 2;
            var pos = center;
            Gizmos.DrawLine(pos, pos + horizontal * Vector2.right);
            Gizmos.DrawLine(pos, pos + horizontal * Vector2.left);
            Gizmos.DrawLine(pos, pos + vertical * Vector2.up);
            Gizmos.DrawLine(pos, pos + vertical * Vector2.down);
#endif
        }

        private void FixedUpdate()
        {
            if (!_isActive) return;
            if (Grounded)
            {
                CurrentMovement = Vector2.MoveTowards(CurrentMovement, Vector2.zero, Time.fixedDeltaTime * Friction);
            }

            var moveDirAngle = Vector2.SignedAngle(Vector2.right, -CurrentMovement);
            _filter.SetNormalAngle(moveDirAngle - 90, moveDirAngle + 90);

            var move = (CurrentMovement + AddedForce) * Time.fixedDeltaTime;
            // 射线检测障碍物
            var center = (Vector2)Box.transform.position + Box.offset;
            var horizontal = Box.size.x / 2;
            var vertical = Box.size.y / 2;
            var pos = center;
            Position = pos;
            var angle = 0f;
            // right
            var hitRight = new List<RaycastHit2D>();
            angle = Mathf.Abs(Vector2.SignedAngle(CurrentMovement, Vector2.right));
            if (angle < 90)
            {
                List<RaycastHit2D> res1 = new List<RaycastHit2D>();
                Physics2D.Raycast(pos, Vector2.right, _filter, res1, horizontal);
                hitRight.AddRange(res1);
            }

            // List<RaycastHit2D> res2 = new List<RaycastHit2D>();
            // Physics2D.Raycast(pos + 0.8f * vertical * Vector2.down, Vector2.right, _filter, res2, horizontal);
            // hitRight.AddRange(res2);
            // List<RaycastHit2D> res3 = new List<RaycastHit2D>();
            // Physics2D.Raycast(pos + 0.8f * vertical * Vector2.up, Vector2.right, _filter, res3, horizontal);
            // hitRight.AddRange(res3);

            var hitLeft = new List<RaycastHit2D>();
            angle = Mathf.Abs(Vector2.SignedAngle(CurrentMovement, Vector2.left));
            if (angle < 90)
            {
                List<RaycastHit2D> res2 = new List<RaycastHit2D>();
                Physics2D.Raycast(pos, Vector2.left, _filter, res2, horizontal);
                hitLeft.AddRange(res2);
            }
            // {
            //     Physics2D.Raycast(pos, Vector2.left, horizontal, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * vertical * Vector2.down, Vector2.left, horizontal, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * vertical * Vector2.up, Vector2.left, horizontal, ObstacleLayer)
            // };
            // up

            var hitUp = new List<RaycastHit2D>();
            angle = Mathf.Abs(Vector2.SignedAngle(CurrentMovement, Vector2.up));
            if (angle < 90)
            {
                List<RaycastHit2D> res3 = new List<RaycastHit2D>();
                Physics2D.Raycast(pos, Vector2.up, _filter, res3, vertical);
                hitUp.AddRange(res3);
            }

            // {
            //     Physics2D.Raycast(pos, Vector2.up, vertical, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.left, Vector2.up, vertical, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.right, Vector2.up, vertical, ObstacleLayer)
            // };
            // down
            var hitDown = new List<RaycastHit2D>();
            angle = Mathf.Abs(Vector2.SignedAngle(CurrentMovement, Vector2.down));
            if (angle < 90)
            {
                List<RaycastHit2D> res4 = new List<RaycastHit2D>();
                Physics2D.Raycast(pos, Vector2.down, _filter, res4, vertical);
                hitDown.AddRange(res4);
            }

            // {
            //     Physics2D.Raycast(pos, Vector2.down, vertical, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.left, Vector2.down, vertical, ObstacleLayer),
            //     Physics2D.Raycast(pos + 0.8f * horizontal * Vector2.right, Vector2.down, vertical, ObstacleLayer)
            // };
            // move
            var rightDistance = horizontal;
            var isHitRight = false;
            foreach (var hit in hitRight)
            {
                if (hit.collider != Box)
                {
                    rightDistance = Mathf.Min(rightDistance, hit.distance);
                    isHitRight = true;
                }
            }

            var leftDistance = horizontal;
            var isHitLeft = false;
            foreach (var hit in hitLeft)
            {
                if (hit.collider != Box)
                {
                    leftDistance = Mathf.Min(leftDistance, hit.distance);
                    isHitLeft = true;
                }
            }

            var upDistance = vertical;
            var isHitUp = false;
            foreach (var hit in hitUp)
            {
                if (hit.collider != Box)
                {
                    upDistance = Mathf.Min(upDistance, hit.distance);
                    isHitUp = true;
                }
            }

            var downDistance = vertical;
            var isHitDown = false;
            foreach (var hit in hitDown)
            {
                if (hit.collider != Box)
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

        public void SetRotation(float r)
        {
            ShowTrans.localRotation = Quaternion.Euler(0, 0, r);
        }

        public void SetRotate(float rotate)
        {
            CurrentRotate = rotate;
        }

        public void SetPosition(Vector2 position)
        {
            _rigidBody.MovePosition(position);
        }

        public void SetActive(bool b)
        {
            _isActive = false;
        }

        public void OnSpawn()
        {
            _isActive = true;
        }

        public void OnDespawn()
        {
        }
    }
}