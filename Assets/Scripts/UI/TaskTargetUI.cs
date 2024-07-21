using System;
using Raccoon.Core;
using UnityEngine;

namespace UI
{
    public class TaskTargetUI : MonoBehaviour
    {
        private TaskManager _owner;
        private Animator _animator;
        private static readonly int IsActive = Animator.StringToHash("IsActive");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _owner = GetComponentInParent<TaskManager>();
        }

        private void Update()
        {
            switch (_owner.CurrentStatus)
            {
                case TaskManager.TaskStatus.Idle:
                    _animator.SetBool(IsActive, false);
                    break;
                case TaskManager.TaskStatus.Complete:
                    _animator.SetBool(IsActive, true);
                    break;
            }
        }
    }
}