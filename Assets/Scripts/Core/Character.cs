using Core;
using Raccoon.Abilities;
using UnityEngine;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(HungerAbility))]
    public class Character : AbstractPawn
    {
        // public HungerAbility Hunger { get; set; }
        public Movement Movement { get; private set; }
        private Vector3 _modelScale;
        private Vector3 _currentScale;
        private Vector3 _flipVecLeft;
        private Vector3 _flipVecRight;
        private bool _lastFaceRight;

        protected override void Awake()
        {
            base.Awake();
            // Hunger = FindAbility<HungerAbility>();
            Movement = FindAbility<Movement>();
        }

        public override void Init()
        {
            base.Init();
            _modelScale = Model.localScale;
            _lastFaceRight = true;
            _flipVecLeft = new Vector3(-1, 1, 1);
            _flipVecRight = new Vector3(1, 1, 1);
        }

        protected override void Update()
        {
            base.Update();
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
    }
}