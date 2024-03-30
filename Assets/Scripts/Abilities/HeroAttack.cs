using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Raccoon.Abilities
{
    public class HeroAttack : HeroAbility
    {
        [SerializeField] private float CoolDown = 1.0f;
        [SerializeField] private BoxCollider2D HitBox;
        private float _timer;
        private bool _isAttack;
        private bool _onAttack;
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
        }

        public override void Initialization()
        {
            base.Initialization();
            _timer = 0;
            _onAttack = false;
        }

        public override void ProcessAbility()
        {
            base.ProcessAbility();
            if (Permitted && !_onAttack && _isAttack)
            {
                Attack();
            }
        }

        private void Attack()
        {
            Owner.Animator.SetTrigger(TriggerAttack);
            _onAttack = true;
        }

        public override void FixedProcessAbility()
        {
            base.FixedProcessAbility();
            if (_onAttack)
            {
                _timer += Time.fixedDeltaTime;
                if (_timer > CoolDown)
                {
                    _onAttack = false;
                    _timer = 0;
                }

                var res = new List<Collider2D>();
                Physics2D.OverlapCollider(HitBox, results: res);
                foreach (var otherBox in res)
                {
                    var loot = otherBox.GetComponent<Loot>();
                    if (loot)
                    {
                        loot.SpawnItems();
                    }
                }
            }
        }
    }
}