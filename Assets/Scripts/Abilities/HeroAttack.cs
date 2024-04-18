using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Raccoon.Abilities
{
    public class HeroAttack : HeroAbility
    {
        [SerializeField] private float CoolDown = 1.0f;
        [SerializeField] private float HitDuration = 1.0f;
        [SerializeField] private GameObject AttackArea;
        [SerializeField] private int Damage;
        private BoxCollider2D _hitBox;
        private float _hitTimer;
        private float _coolDownTimer;
        private bool _isAttack;
        private bool _onAttack;
        private bool _onCoolDown;
        private static readonly int TriggerAttack = Animator.StringToHash("Attack");


        protected override void HandleInput()
        {
            base.HandleInput();
            _isAttack = InputManager.Attack;
        }

        public override void ResetInput()
        {
            base.ResetInput();
            _isAttack = false;
            _onAttack = false;
            _onCoolDown = false;
            AttackArea.SetActive(false);
        }

        public override void Initialization()
        {
            base.Initialization();
            _hitTimer = 0;
            _coolDownTimer = 0;
            _hitBox = AttackArea.GetComponent<BoxCollider2D>();
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            if (Permitted && !_onAttack && !_onCoolDown && _isAttack)
            {
                Attack();
            }
        }

        private void Attack()
        {
            Owner.Animator.SetTrigger(TriggerAttack);
            _onAttack = true;
            _onCoolDown = true;
            AttackArea.SetActive(true);
        }

        public override void FixedProcessAbility()
        {
            base.FixedProcessAbility();
            if (_onCoolDown)
            {
                _coolDownTimer += Time.fixedDeltaTime;
                if (_coolDownTimer > CoolDown)
                {
                    _coolDownTimer = 0;
                    _onCoolDown = false;
                }
            }

            if (_onAttack)
            {
                _hitTimer += Time.fixedDeltaTime;
                if (_hitTimer > HitDuration)
                {
                    _hitTimer = 0;
                    _onAttack = false;
                    AttackArea.SetActive(false);
                }

                var res = new List<Collider2D>();
                Physics2D.OverlapCollider(_hitBox, res);
                foreach (var otherBox in res)
                {
                    var hit = otherBox.GetComponent<HitComponent>();
                    if (hit)
                    {
                        hit.OnHit(Damage, Owner.Controller.Position);
                    }
                }
            }
        }
    }
}