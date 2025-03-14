using UnityEngine;
using UnityEngine.InputSystem;

namespace Tools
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
            if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                _animator.SetTrigger(Bounce);
            }
        }
    }
}