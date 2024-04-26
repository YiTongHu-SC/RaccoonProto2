using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Matrix;
using Raccoon.Abilities;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Raccoon
{
    public enum HeroWalkState
    {
        Idle,
        Walk
    }

    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(HungerComponent))]
    public class Hero : MonoBehaviour
    {
        [SerializeField] private Transform Model;
        private HeroAbility[] _abilities;
        public PawnController Controller { get; private set; }
        public Animator Animator { get; private set; }
        private static readonly int Walking = Animator.StringToHash("Walking");
        public HeroWalkState HeroWalkState;
        private Vector3 _modelScale;
        private Vector3 _currentScale;
        private Vector3 _flipVecLeft;
        private Vector3 _flipVecRight;
        private bool _lastFaceRight;
        private ShadowCaster2D _shadowCaster2D;
        public HeroMovement Movement { get; private set; }
        public HealthComponent Health { get; set; }
        public HungerComponent Hunger { get; set; }
        public Vector3 Position => transform.position;

        private void Awake()
        {
            Controller = GetComponent<PawnController>();
            _abilities = GetComponents<HeroAbility>();
            Animator = Model.GetComponent<Animator>();
            Health = GetComponent<HealthComponent>();
            Hunger = GetComponent<HungerComponent>();
        }

        public void Initialize()
        {
            Health.Init();
            HeroWalkState = HeroWalkState.Idle;
            foreach (var ability in _abilities)
            {
                ability.SetOwner(this);
                ability.SetInputManager(GameData.Instance.InputManager);
                ability.Initialization();
                ability.ResetInput();
            }

            Movement = FindAbility<HeroMovement>();
            _modelScale = Model.localScale;
            _lastFaceRight = true;
            _flipVecLeft = new Vector3(-1, 1, 1);
            _flipVecRight = new Vector3(1, 1, 1);
        }

        private void Update()
        {
            foreach (var ability in _abilities)
            {
                ability.InternalHandleInput();
                ability.ProcessAbility();
            }

            UpdateModelFace();
            UpdateAnimators();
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

        private void UpdateAnimators()
        {
            switch (HeroWalkState)
            {
                case HeroWalkState.Idle:
                    Animator.SetBool(Walking, false);
                    break;
                case HeroWalkState.Walk:
                    Animator.SetBool(Walking, true);
                    break;
            }
        }

        private void FixedUpdate()
        {
            foreach (var ability in _abilities)
            {
                ability.FixedProcessAbility();
            }
        }

        public T FindAbility<T>() where T : HeroAbility
        {
            Type searchedAbilityType = typeof(T);

            foreach (HeroAbility ability in _abilities)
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