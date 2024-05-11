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
        public int WorkAmount = 100;
        private SpriteRenderer _spriteRenderer;
        public WorkState WorkState { get; private set; }
        public bool WorkEnabled { get; set; }
        public int CurrentWork { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public Int2Cell CurrentCell { get; private set; }

        public void SetPos()
        {
            transform.position = CurrentCell.Center;
        }

        public void SetCurrent(Int2Cell cell)
        {
            CurrentCell = cell;
        }

        public void OnSpawn()
        {
            _spriteRenderer.color = Color.green;
            WorkEnabled = true;
            CurrentWork = 0;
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

            CurrentWork += val;
            CurrentWork = Mathf.Clamp(CurrentWork, 0, WorkAmount);
            if (CurrentWork == WorkAmount)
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