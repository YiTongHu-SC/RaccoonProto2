using System;
using UnityEngine;

namespace UI
{
    public class LoadingAnimator : MonoBehaviour
    {
        private Animator _animator;
        private static readonly int Move = Animator.StringToHash("Move");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Start()
        {
            _animator.SetTrigger(Move);
        }
    }
}