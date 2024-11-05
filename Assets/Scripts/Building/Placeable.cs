using System.Collections.Generic;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum WorkState
    {
        Idle,
        Done
    }

    public class Placeable : Pawn
    {
        [SerializeField] private bool InitWorkDone;
        public int WorkLoad = 100;
        public int RealWorkLoad { get; private set; }
        public WorkState WorkState { get; private set; }
        public bool WorkEnabled { get; set; }
        public int CurrentProgress { get; protected set; }
        public HexCell CurrentCell => CellHold.Cell;
        public CellHold CellHold { get; private set; }
        public ItemData ItemData { get; private set; }
        public ItemType ItemType => ItemData.ItemType;
        public int ItemID => ItemData.ItemID;
        public Character CurrentWorker;

        protected Animator PawnAnimator;

        private static readonly int Bounce = Animator.StringToHash("Bounce");
        public List<HexCell> Neighbours { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            PawnAnimator = GetComponentInChildren<Animator>();
        }

        protected override void Start()
        {
            base.Start();
            InputMode = InputMode.None;
            CurrentWorker = null;
        }

        public virtual void SetItemData(int itemId)
        {
            ItemData = GameData.Instance.ItemDataManager.GetItemData(itemId);
            SetWorkLoad(WorkLoad);
        }

        private void SetPos()
        {
            transform.position = CurrentCell.Coord.Position;
        }


        public void SetCurrent(CellHold cell)
        {
            CellHold = cell;
            SetPos();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetWorker(null);
            WorkEnabled = true;
            CurrentProgress = 0;
            SetWorkState(InitWorkDone ? WorkState.Done : WorkState.Idle);
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            WorkEnabled = false;
        }

        public void RefreshBuildingNeighbour()
        {
            int addScope = ItemData.CanAddScope ? CurrentCell.PlaceableData.TotalScope : 0;
            Neighbours = CurrentCell.GetNeighbours(ItemData.Scope + addScope);
        }

        public void DoWorkPercent(float percent)
        {
            if (WorkState == WorkState.Done)
            {
                return;
            }

            var val = (int)(RealWorkLoad * percent);
            OverrideWork(val);
        }

        public void DoWork(int val)
        {
            if (WorkState == WorkState.Done)
            {
                return;
            }

            OverrideWork(val);
        }

        protected virtual void OverrideWork(int val)
        {
            CurrentProgress += val;
            CurrentProgress = Mathf.Clamp(CurrentProgress, 0, RealWorkLoad);
            if (CurrentProgress == RealWorkLoad)
            {
                WorkDone();
            }
        }

        protected virtual void WorkDone()
        {
            if (IsDead) return;
            SetWorkState(WorkState.Done);
        }

        public void SetWorkState(WorkState w)
        {
            WorkState = w;
        }

        protected override void DespawnSelf()
        {
            GameEvent.Instance.OnPawnDespawn.RaiseEvent(this.CellHold);
            CellHold.DetachBuilding();
            base.DespawnSelf();
        }

        public void TriggerBounce()
        {
            if (!PawnAnimator)
            {
                PawnAnimator = GetComponentInChildren<Animator>();
            }

            PawnAnimator?.SetTrigger(Bounce);
        }

        public override void OnPlacePawn()
        {
            TriggerBounce();
            base.OnPlacePawn();
        }

        public void ResetWork()
        {
            CurrentProgress = 0;
            SetWorkState(WorkState.Idle);
        }

        public void SetWorkLoad(int workLoad)
        {
            WorkLoad = workLoad;
            RealWorkLoad = WorkLoad * RaccoonMath.IntRate;
        }

        public void SetWorker(Character pawn)
        {
            CurrentWorker = pawn;
        }

        public virtual void GetSavingData(out List<string> output)
        {
            output = new List<string>();
        }

        public virtual void CopyFromSavingData(List<string> output, WorkState workState, int progress)
        {
            SetWorkState(workState);
            CurrentProgress = progress;
        }
    }
}