using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Raccoon.Abilities
{
    public class Work : Ability
    {
        [SerializeField] private Vector2 WorkSize;
        [SerializeField] private float CoolDown = 2.0f;
        [SerializeField] private float WorkAfter = 1.0f;
        public LayerMask WorkLayer;
        private BoxCollider2D _hitBox;
        private WorkAbleObject _currentWork;

        // Ability
        private float _hitTimer;
        private float _coolDownTimer;
        private bool _isActive;
        public bool OnAbility { get; private set; }
        public bool OnCoolDown { get; private set; }
        private ContactFilter2D _filter;

        private void Start()
        {
            _filter = new ContactFilter2D
            {
                useNormalAngle = false,
                useLayerMask = true,
                useTriggers = true
            };

            _filter.layerMask = WorkLayer;
        }

        protected override void HandleInput()
        {
            base.HandleInput();
            _isActive = InputManager.Work;
        }

        public override void ResetInput()
        {
            base.ResetInput();
            _isActive = false;
            OnAbility = false;
            OnCoolDown = false;
        }

        public override void InitAbility()
        {
            base.InitAbility();
            _hitTimer = 0;
            _coolDownTimer = 0;
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            if (Permitted && !OnAbility && !OnCoolDown && _isActive)
            {
                DoWork();
            }
        }

        private void DoWork()
        {
            var colliders = new List<Collider2D>();
            Physics2D.OverlapBox(Owner.Position, WorkSize, 0, _filter, colliders);
            foreach (var col in colliders)
            {
                if (col.gameObject.TryGetComponent(out WorkAbleObject workObj))
                {
                    if (workObj.IsWorkAble)
                    {
                        workObj.SetOwner(this.Owner);
                        _currentWork = workObj;
                        OnAbility = true;
                        OnCoolDown = true;
                        return;
                    }
                }
            }
        }

        public override void FixedProcessAbility()
        {
            base.FixedProcessAbility();
            if (OnCoolDown)
            {
                _coolDownTimer += Time.fixedDeltaTime;
                if (_coolDownTimer > CoolDown)
                {
                    _coolDownTimer = 0;
                    OnCoolDown = false;
                }
            }

            if (OnAbility)
            {
                _hitTimer += Time.fixedDeltaTime;
                if (_hitTimer > WorkAfter)
                {
                    _hitTimer = 0;
                    OnAbility = false;
                    _currentWork.Perform();
                }
            }
        }
    }
}