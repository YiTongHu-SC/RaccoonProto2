using System;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using MatrixTools;
using Raccoon.Grid;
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
        public bool Occupy = true;
        public int WorkLoad = 100;
        public WorkState WorkState { get; private set; }
        public bool WorkEnabled { get; set; }
        public int CurrentProgress { get; private set; }
        public InputManager OwnerInput { get; set; }
        public HexCell CurrentCell { get; private set; }
        private List<WorkComponent> _workComponents;

        public delegate void CallBack();

        public CallBack OnWorkDone;

        private void Awake()
        {
            _workComponents = GetComponents<WorkComponent>().ToList();
            foreach (var workComponent in _workComponents)
            {
                workComponent.SetOwner(this);
            }
        }

        private void Start()
        {
            foreach (var workComponent in _workComponents)
            {
                workComponent.Init();
            }
        }

        private void SetPos()
        {
            transform.position = CurrentCell.Coordinates.Position;
        }

        public void SetInput(InputManager inputManager)
        {
            OwnerInput = inputManager;
        }

        public void SetCurrentCell(HexCell cell)
        {
            CurrentCell = cell;
            SetPos();
        }

        public void OnSpawn()
        {
            WorkEnabled = true;
            CurrentProgress = 0;
            SetState(WorkState.Idle);
            foreach (var workComponent in _workComponents)
            {
                workComponent.ResetComponent();
            }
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
            SetState(WorkState.Done);
            OnWorkDone?.Invoke();
        }

        public void SetState(WorkState w)
        {
            WorkState = w;
        }

        public void DespawnSelf()
        {
            LeanPool.Despawn(this);
        }

        private void FixedUpdate()
        {
            foreach (var workComponent in _workComponents)
            {
                workComponent.FixedTick(Time.fixedDeltaTime);
            }
        }
    }
}