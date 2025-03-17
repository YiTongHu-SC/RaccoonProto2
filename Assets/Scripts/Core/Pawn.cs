using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Core;
using Core.Input;
using Lean.Pool;
using NodeCanvas.BehaviourTrees;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public abstract class Pawn : MonoBehaviour, IPoolable
    {
        [SerializeField] private bool FlipWhenMove = false;
        [SerializeField] private bool InitRandomFlip = false;
        [SerializeField] public InputMode InputMode;
        [SerializeField] private float PosOffset = 0;
        public float ShowTipOffset;
        public bool CanTriggerClick = false;
        public bool ClickCostStamina = true;
        public bool IsClickCostCoins = false;
        private Transform _model;
        private List<ISetMaterial> ModelSetUps { get; set; }
        private Vector3 _modelScale;
        private bool _faceRight;
        public PawnController Controller { get; private set; }
        public InputManager InputManager { get; private set; }
        private BehaviourTreeOwner _behaviourTreeOwner;
        private List<PawnComponent> PawnComponents { get; set; }
        public Vector2 Position => Controller.Position;
        public Vector2 OffsetPos => Position + PosOffset * Vector2.up;
        protected bool IsVisible { get; set; }

        private static readonly Vector3 Left = new(-1, 1, 1);
        private static readonly Vector3 Right = new(1, 1, 1);
        public bool IsDead { get; private set; }
        private static readonly int Bounce = Animator.StringToHash("Bounce");
        public long ClickCostCoins { get; private set; }
        protected Animator PawnAnimator;
        public UnityAction<long> OnGotFood;
        public UnityAction<long> OnGotCoins;
        public Pawn CurrentWorker;
        public bool IsInteractable { get; set; }

        protected virtual void Awake()
        {
            _model = transform.GetChild(0);
            _modelScale = _model.localScale;
            Controller = GetComponent<PawnController>();
            TryGetComponent(out _behaviourTreeOwner);
            ModelSetUps = new List<ISetMaterial>();
            foreach (var materialAutoSetUp in _model.GetComponentsInChildren<ISetMaterial>())
            {
                ModelSetUps.Add(materialAutoSetUp);
            }

            PawnAnimator = GetComponentInChildren<Animator>();
        }

        protected virtual void Start()
        {
            Controller.Init();
        }

        protected virtual void Init()
        {
            if (InitRandomFlip)
            {
                if (Random.value > 0.5f)
                {
                    _faceRight = true;
                    SetModelFace(Right);
                }
                else
                {
                    _faceRight = false;
                    SetModelFace(Left);
                }
            }
            else
            {
                _faceRight = true;
                SetModelFace(Right);
            }

            switch (InputMode)
            {
                case InputMode.None:
                    break;
                case InputMode.Player:
                    SetInput(GameData.Instance.InputManager);
                    InputManager.Owner = this;
                    break;
                case InputMode.Game:
                    var input = GetComponent<InputManager>();
                    SetInput(input);
                    InputManager.Owner = this;
                    break;
            }

            PawnComponents = GetComponents<PawnComponent>().ToList();
            foreach (var component in PawnComponents)
            {
                component.SetOwner(this);
                component.Init();
            }
        }

        private void SetModelFace(Vector3 face)
        {
            var scale = _modelScale;
            scale.Scale(face);
            _model.localScale = scale;
        }

        private void SetInput(InputManager inputManager)
        {
            InputManager = inputManager;
        }

        public void SetWorker(Character pawn)
        {
            CurrentWorker = pawn;
        }

        protected virtual void Update()
        {
            if (FlipWhenMove)
            {
                if (_faceRight && Controller.Movement.x < 0)
                {
                    SetModelFace(Left);
                    _faceRight = false;
                }
                else if (!_faceRight && Controller.Movement.x > 0)
                {
                    SetModelFace(Right);
                    _faceRight = true;
                }
            }
        }

        public virtual void OnSpawn()
        {
            IsDead = false;
            Init();
            SetOutline(false);
            SetWorker(null);
            IsInteractable = true;
        }

        public virtual void OnDespawn()
        {
            foreach (var pawnComponent in PawnComponents)
            {
                pawnComponent.OnDespawn();
            }

            GameData.Instance.TryRemovePawn(this);
            IsInteractable = false;
        }

        public virtual void Tick(float deltaTime)
        {
            _behaviourTreeOwner?.Tick();

            foreach (var component in PawnComponents)
            {
                component.HandleInput();
            }

            foreach (var component in PawnComponents)
            {
                component.Tick(Time.deltaTime);
            }
        }

        public virtual void FixedTick(float deltaTime)
        {
            Controller.FixedTick(deltaTime);
            foreach (var component in PawnComponents)
            {
                component.FixedTick(deltaTime);
            }
        }

        public HexCoordinates GetCurrentCoord()
        {
            return HexCoordinates.FromPosition(Position);
        }

        public virtual void OnPlacePawn()
        {
            foreach (var component in PawnComponents)
            {
                component.OnPlace();
            }
        }

        public virtual void SetVisibility(bool visible)
        {
            IsVisible = visible;
            foreach (var setUp in ModelSetUps)
            {
                setUp.SetVisible(visible);
            }
        }

        public virtual void SetOutline(bool enable)
        {
            foreach (var setUp in ModelSetUps)
            {
                setUp.SetOutline(enable);
            }
        }

        public void KillSelfDelay(float delay)
        {
            if (IsDead) return;
            IsDead = true;
            StartCoroutine(DelayKillSelfCoro(delay));
        }

        public void KillSelf()
        {
            if (IsDead) return;
            IsDead = true;
            DespawnSelf();
        }

        // public void KillSelfSilence()
        // {
        //     if (IsDead) return;
        //     IsDead = true;
        //     LeanPool.Despawn(this);
        // }

        IEnumerator DelayKillSelfCoro(float delay)
        {
            yield return new WaitForSeconds(delay);
            DespawnSelf();
        }

        protected virtual void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public virtual void OnTriggerPawn(Pawn origin)
        {
            foreach (var component in PawnComponents)
            {
                component.OnTriggerPawn(origin);
            }
        }

        public virtual void OnTriggerClick()
        {
            foreach (var component in PawnComponents)
            {
                component.OnTriggerClick();
            }
        }

        public virtual void RefreshComponent()
        {
            if (IsDead) return;
            foreach (var component in PawnComponents)
            {
                component.OnRefresh();
            }
        }

        public bool HasComponent(Type t)
        {
            return PawnComponents.Any(pawnComponent => t == pawnComponent.GetType());
        }

        public void SetClickCoins(long cost)
        {
            ClickCostCoins = cost;
        }

        public void TriggerBounce()
        {
            if (!PawnAnimator)
            {
                PawnAnimator = GetComponentInChildren<Animator>();
            }

            PawnAnimator?.SetTrigger(Bounce);
        }
    }
}