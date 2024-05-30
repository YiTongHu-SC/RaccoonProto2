using UnityEngine;

namespace Raccoon.Core
{
    public class Piggy : Placeable
    {
        private Animator _animator;
        private static readonly int IsFull = Animator.StringToHash("IsFull");

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            _animator.SetBool(IsFull, true);
        }
    }
}