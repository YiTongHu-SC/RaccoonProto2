using System;
using UnityEngine;

namespace Raccoon.Tool
{
    public class DebugTriggerBounce : MonoBehaviour
    {
        private Animator _animator;
        private static readonly int Bounce = Animator.StringToHash("Bounce");

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                _animator.SetTrigger(Bounce);
            }
        }
    }
}