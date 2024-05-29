using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum WorkState
    {
        Idle,
        Process,
        Done
    }

    public class Building : MonoBehaviour, IPoolable
    {
        public int WorkLoad = 100;
        public WorkState WorkState { get; private set; }
        public bool WorkEnabled { get; set; }
        public int CurrentProgress { get; private set; }
        public InputManager OwnerInput { get; set; }
        public HexCell CurrentCell { get; private set; }
        public CellHold CellHold { get; private set; }
        private List<WorkComponent> _workComponents;
        public ItemData ItemData { get; private set; }

        protected virtual void Awake()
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

        public virtual void SetItemData(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
        }

        private void SetPos()
        {
            transform.position = CurrentCell.Coord.Position;
        }

        public void SetInput(InputManager inputManager)
        {
            OwnerInput = inputManager;
        }

        public void SetCurrent(CellHold cell)
        {
            CellHold = cell;
            CurrentCell = cell.Cell;
            SetPos();
        }

        public virtual void OnSpawn()
        {
            WorkEnabled = true;
            CurrentProgress = 0;
            SetBuildingState(WorkState.Idle);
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

        protected virtual void WorkDone()
        {
            SetBuildingState(WorkState.Done);
        }

        public void SetBuildingState(WorkState w)
        {
            WorkState = w;
        }

        protected void DespawnSelf()
        {
            CellHold.DetachBuilding();
            LeanPool.Despawn(this);
        }

        public virtual void FixedUpdate()
        {
            foreach (var workComponent in _workComponents)
            {
                workComponent.FixedTick(Time.fixedDeltaTime);
            }

            FixedTick(Time.fixedDeltaTime);
        }

        public virtual void Update()
        {
        }

        public virtual void FixedTick(float deltaTime)
        {
        }
    }
}