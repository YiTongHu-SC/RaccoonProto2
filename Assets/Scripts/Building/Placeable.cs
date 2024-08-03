using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlaceableData
    {
        public List<float> PriceMultipliers { get; private set; } = new();
        public List<int> PriceAddons { get; private set; } = new();
        public List<int> FoodNumAddons { get; private set; } = new();
        public List<float> GrowSpeedMultipliers { get; private set; } = new();

        public List<float> MoveSpeedUpMultipliers { get; private set; } = new();
        public List<float> WorkSpeedUpMultipliers { get; private set; } = new();
        public List<float> BuildingBuffMultipliers { get; private set; } = new();

        public float TotalPriceMultiplier
        {
            get { return 1f + PriceMultipliers.Sum() * TotalBuildingBuffMultiplier; }
        }

        public int TotalPriceAddon
        {
            get { return Mathf.RoundToInt(PriceAddons.Sum() * TotalBuildingBuffMultiplier); }
        }

        public int TotalFoodNumAddon
        {
            get { return Mathf.RoundToInt(FoodNumAddons.Sum() * TotalBuildingBuffMultiplier); }
        }

        public float TotalGrowSpeedMultiplier
        {
            get { return 1f + GrowSpeedMultipliers.Sum() * TotalBuildingBuffMultiplier; }
        }

        public float TotalMoveSpeedUpMultiplier
        {
            get { return 1f + MoveSpeedUpMultipliers.Sum() * TotalBuildingBuffMultiplier; }
        }

        public float TotalWorkSpeedUpMultiplier
        {
            get { return 1f + WorkSpeedUpMultipliers.Sum() * TotalBuildingBuffMultiplier; }
        }

        private float TotalBuildingBuffMultiplier
        {
            get { return 1f + BuildingBuffMultipliers.Sum(); }
        }

        public void AddMoveSpeedUpMultipliers(float val)
        {
            MoveSpeedUpMultipliers.Add(val);
        }

        public void AddWorkSpeedUpMultipliers(float val)
        {
            WorkSpeedUpMultipliers.Add(val);
        }

        public void AddGrowSpeedMultipliers(float val)
        {
            GrowSpeedMultipliers.Add(val);
        }

        public void AddPriceMultiplier(float val)
        {
            PriceMultipliers.Add(val);
        }

        public void AddPriceAddon(int addon)
        {
            PriceAddons.Add(addon);
        }

        public void AddFoodNumAddon(int addon)
        {
            FoodNumAddons.Add(addon);
        }

        public void AddBuildingBuffMultiplier(float multiplier)
        {
            BuildingBuffMultipliers.Add(multiplier);
        }
    }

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
        public Pawn CurrentWorker;

        protected Animator PawnAnimator { get; private set; }

        private static readonly int Bounce = Animator.StringToHash("Bounce");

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
            WorkEnabled = true;
            CurrentProgress = 0;
            SetWorkState(InitWorkDone ? WorkState.Done : WorkState.Idle);
            GameEvent.Instance.TouchGroundEvent.EventRaised += UpdateTouchStatus;
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            WorkEnabled = false;
            GameEvent.Instance.TouchGroundEvent.EventRaised -= UpdateTouchStatus;
        }

        protected virtual void UpdateTouchStatus(Vector3 position)
        {
            HexCoordinates coord = HexCoordinates.FromPosition(position);
            SetOutline(Equals(this.CellHold.Cell.Coord, coord));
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
            SetWorker(null);
        }

        public void SetWorkState(WorkState w)
        {
            WorkState = w;
        }

        protected override void DespawnSelf()
        {
            CellHold.DetachBuilding();
            base.DespawnSelf();
        }

        public void TriggerBounce()
        {
            PawnAnimator.SetTrigger(Bounce);
        }

        public override void OnPlacePawn()
        {
            TriggerBounce();
            // GameData.Instance.SoundManager.PlayPlace();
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

        public void SetWorker(Pawn pawn)
        {
            CurrentWorker = pawn;
        }
    }
}