using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using NodeCanvas.BehaviourTrees;
using Raccoon.Ability;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public abstract class Pawn : MonoBehaviour, IPoolable
    {
        [SerializeField] private Transform Model;
        [SerializeField] private bool FlipWhenMove;
        [SerializeField] public InputMode InputMode;
        [SerializeField] private float Offset;
        public float ShowTipOffset;
        public bool CanTriggerClick = false;
        public bool ClickCostStamina = true;
        private List<Material> ModelMaterials { get; set; }
        private Vector3 _modelScale;
        private bool _faceRight;
        public PawnController Controller { get; private set; }
        public InputManager InputManager { get; private set; }
        private BehaviourTreeOwner _behaviourTreeOwner;
        private List<PawnComponent> PawnComponents { get; set; }
        public Vector2 Position => Controller.Position;
        public Vector2 OffsetPos => Position + Offset * Vector2.up;
        private bool IsVisible { get; set; }

        private static readonly Vector3 Left = new Vector3(-1, 1, 1);
        private static readonly Vector3 Right = new Vector3(1, 1, 1);
        private static readonly int Alpha = Shader.PropertyToID("_Alpha");
        private static readonly int OutlineThickness = Shader.PropertyToID("_OutlineThickness");
        public bool IsDead { get; set; }

        protected virtual void Awake()
        {
            Debug.Log("Pawn Awake");
            _modelScale = Model.localScale;
            Controller = GetComponent<PawnController>();
            TryGetComponent(out _behaviourTreeOwner);
            ModelMaterials = new List<Material>();
            foreach (var sprite in Model.GetComponentsInChildren<SpriteRenderer>())
            {
                ModelMaterials.Add(sprite.material);
            }
        }

        protected virtual void Start()
        {
            Debug.Log("Pawn Start");
            Controller.Init();
        }

        protected virtual void Init()
        {
            _faceRight = true;
            SetModelFace(Right);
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
            Model.localScale = scale;
        }

        private void SetInput(InputManager inputManager)
        {
            InputManager = inputManager;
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
        }

        public virtual void OnDespawn()
        {
            foreach (var pawnComponent in PawnComponents)
            {
                pawnComponent.OnDespawn();
            }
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

        public void SetVisibility(bool visible)
        {
            IsVisible = visible;
            foreach (var material in ModelMaterials)
            {
                material.SetFloat(Alpha, IsVisible ? 1 : 0);
            }
        }

        public virtual void SetOutline(bool enable)
        {
            foreach (var material in ModelMaterials)
            {
                material.SetFloat(OutlineThickness, enable ? 1 : 0);
            }
        }

        public void KillSelfDelay(float delay)
        {
            IsDead = true;
            StartCoroutine(DelayKillSelfCoro(delay));
        }

        IEnumerator DelayKillSelfCoro(float delay)
        {
            yield return new WaitForSeconds(delay);
            DespawnSelf();
        }

        protected virtual void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        public virtual void OnTriggerPawn()
        {
            foreach (var component in PawnComponents)
            {
                component.OnTriggerPawn();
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
            foreach (var component in PawnComponents)
            {
                component.OnRefresh();
            }
        }
    }
}