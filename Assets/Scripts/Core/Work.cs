using System;
using Lean.Pool;
using MatrixTools;
using UnityEngine;

namespace Raccoon.Core
{
    public enum WorkState
    {
        Idle,
        Process,
        Done
    }

    public class Work : MonoBehaviour, IPoolable
    {
        public int WorkLoad = 100;
        private SpriteRenderer _spriteRenderer;
        public WorkState WorkState { get; private set; }
        public bool WorkEnabled { get; set; }
        public int CurrentProgress { get; private set; }
        public InputManager OwnerInput { get; set; }
        public Int2Cell CurrentCell { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public void SetPos()
        {
            transform.position = CurrentCell.Center;
        }

        public void SetInput(InputManager inputManager)
        {
            OwnerInput = inputManager;
        }

        public void SetCurrent(Int2Cell cell)
        {
            CurrentCell = cell;
        }

        public void OnSpawn()
        {
            _spriteRenderer.color = Color.green;
            WorkEnabled = true;
            CurrentProgress = 0;
            SetState(WorkState.Idle);
        }

        public void OnDespawn()
        {
            WorkEnabled = false;
        }

        public void DoWork(int val)
        {
            if (WorkState == WorkState.Done)
            {
                return;
            }

            CurrentProgress += val;
            CurrentProgress = Mathf.Clamp(CurrentProgress, 0, WorkLoad);
            if (CurrentProgress == WorkLoad)
            {
                WorkDone();
            }
        }

        private void WorkDone()
        {
            _spriteRenderer.color = Color.magenta;
            SetState(WorkState.Done);
        }

        public void SetState(WorkState w)
        {
            WorkState = w;
        }
    }
}