using System;
using Lean.Pool;
using UnityEngine;

namespace Core
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public abstract class Pawn : MonoBehaviour, IPoolable
    {
        [SerializeField] private Transform Model;
        [SerializeField] private bool FlipWhenMove;
        private Vector3 _modelScale;
        private bool _faceRight;
        public PawnController Controller { get; private set; }
        public InputManager InputManager { get; private set; }
        private static Vector3 _left = new Vector3(-1, 1, 1);
        private static Vector3 _right = new Vector3(1, 1, 1);

        private void Awake()
        {
            _modelScale = Model.localScale;
            Controller = GetComponent<PawnController>();
        }

        private void Start()
        {
            Controller.Init();
            Init();
        }

        protected virtual void Init()
        {
            _faceRight = true;
        }

        public void SetModelFace(Vector3 face)
        {
            var scale = _modelScale;
            scale.Scale(face);
            Model.localScale = scale;
        }

        public void SetInput(InputManager inputManager)
        {
            InputManager = inputManager;
        }

        private void Update()
        {
            if (FlipWhenMove)
            {
                if (_faceRight && Controller.Movement.x < 0)
                {
                    SetModelFace(_left);
                    _faceRight = false;
                }
                else if (!_faceRight && Controller.Movement.x > 0)
                {
                    SetModelFace(_right);
                    _faceRight = true;
                }
            }

            // DEBUG: 角色移动
            Controller.Movement = 3.0f * InputManager.Move;
        }

        protected virtual void FixedUpdate()
        {
            // TODO: 在GameController 中 Tick
            Controller.Tick(Time.fixedDeltaTime);
        }

        public virtual void OnSpawn()
        {
        }

        public virtual void OnDespawn()
        {
        }
    }
}