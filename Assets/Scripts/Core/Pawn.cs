using System;
using System.Collections.Generic;
using System.Linq;
using Buff;
using Lean.Pool;
using Matrix;
using Raccoon;
using Raccoon.Abilities;
using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public enum InputMethod
    {
        None,
        Input,
        AI
    }

    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    [RequireComponent(typeof(HealthComponent))]
    public abstract class Pawn : MonoBehaviour, IPoolable
    {
        [SerializeField] public InputMethod InputMethod = InputMethod.None;
        [SerializeField] protected Transform Model;
        public Animator Animator { get; private set; }
        public PawnController Controller { get; private set; }
        public Movement Movement { get; private set; }
        public HealthComponent Health { get; set; }
        public BuffObject BuffObject { get; set; }
        public Vector3 Position => transform.position;
        protected List<Ability> Abilities;
        private Vector3 _modelScale;
        private Vector3 _currentScale;
        private Vector3 _flipVecLeft;
        private Vector3 _flipVecRight;
        private bool _lastFaceRight;

        protected virtual void Awake()
        {
            Controller = GetComponent<PawnController>();
            Abilities = GetComponents<Ability>().ToList();
            Health = GetComponent<HealthComponent>();
            Animator = Model.GetComponent<Animator>();
            BuffObject = GetComponentInChildren<BuffObject>();
            Movement = FindAbility<Movement>();
        }

        protected virtual void Start()
        {
            Abilities.Sort(Comparison);
        }

        private static int Comparison(Ability x, Ability y)
        {
            return y.Order - x.Order;
        }

        public virtual void Init()
        {
            _modelScale = Model.localScale;
            _lastFaceRight = true;
            _flipVecLeft = new Vector3(-1, 1, 1);
            _flipVecRight = new Vector3(1, 1, 1);
            Health.Init();

            switch (InputMethod)
            {
                case InputMethod.Input:
                    foreach (var ability in Abilities)
                    {
                        ability.SetInputManager(GameData.Instance.InputManager);
                    }

                    break;
                case InputMethod.AI:
                    var input = GetComponent<PawnInputManager>();
                    foreach (var ability in Abilities)
                    {
                        ability.SetInputManager(input);
                    }

                    break;
            }

            // ability
            foreach (var ability in Abilities)
            {
                ability.SetOwner(this);
                ability.InitAbility();
                ability.ResetInput();
            }

            BuffObject.Init(this);
        }

        public virtual void OnSpawn()
        {
        }

        public virtual void OnDespawn()
        {
        }

        protected virtual void FixedUpdate()
        {
            foreach (var ability in Abilities)
            {
                ability.FixedProcessAbility();
            }

            BuffObject.TickBuff();
        }

        protected virtual void Update()
        {
            foreach (var ability in Abilities)
            {
                ability.InternalHandleInput();
                ability.ProcessAbility();
            }

            UpdateModelFace();
        }

        private void UpdateModelFace()
        {
            if (Movement.CurrentInput.x > 0)
            {
                if (!_lastFaceRight)
                {
                    _currentScale = _modelScale;
                    _currentScale.Scale(_flipVecRight);
                    Model.localScale = _currentScale;
                    _lastFaceRight = true;
                }
            }
            else if (Movement.CurrentInput.x < 0)
            {
                if (_lastFaceRight)
                {
                    _currentScale = _modelScale;
                    _currentScale.Scale(_flipVecLeft);
                    Model.localScale = _currentScale;
                    _lastFaceRight = false;
                }
            }
        }

        public T FindAbility<T>() where T : Ability
        {
            // Type searchedAbilityType = typeof(T);
            foreach (Ability ability in Abilities)
            {
                if (ability is T characterAbility)
                {
                    return characterAbility;
                }
            }

            return null;
        }
    }
}