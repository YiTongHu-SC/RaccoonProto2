using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Raccoon.Abilities
{
    public class Attack : Ability
    {
        [SerializeField] private float CoolDown = 1.0f;
        [SerializeField] private float HitDuration = 1.0f;

        [SerializeField] private int Damage;

        // Ability
        private HitBox _hitBox;
        private Work _work;
        private float _hitTimer;
        private float _coolDownTimer;
        private bool _isActive;
        private bool OnAbility { get; set; }
        private bool OnCoolDown { get; set; }
        private static readonly int TriggerAttack = Animator.StringToHash("Attack");

        protected override void HandleInput()
        {
            base.HandleInput();
            if (_work && (_work.OnAbility || _work.OnCoolDown))
            {
                _isActive = false;
            }
            else
            {
                _isActive = InputManager.Attack;
            }
        }

        public override void ResetInput()
        {
            base.ResetInput();
            _isActive = false;
            OnAbility = false;
            OnCoolDown = false;
            _hitBox.gameObject.SetActive(false);
        }

        public override void InitAbility()
        {
            base.InitAbility();
            _hitTimer = 0;
            _coolDownTimer = 0;
            _work = Owner.FindAbility<Work>();
            _hitBox = GetComponentInChildren<HitBox>();
            _hitBox.Damage = Damage;
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            if (Permitted && !OnAbility && !OnCoolDown && _isActive)
            {
                DoAttack();
            }
        }

        private void DoAttack()
        {
            Owner.Animator.SetTrigger(TriggerAttack);
            OnAbility = true;
            OnCoolDown = true;
            _hitBox.gameObject.SetActive(true);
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
                if (_hitTimer > HitDuration)
                {
                    _hitTimer = 0;
                    OnAbility = false;
                    _hitBox.gameObject.SetActive(false);
                }
            }
        }
    }
}