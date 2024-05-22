using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PlantStatus
    {
        Idle,
        Grow,
        Mature,
        Harvest
    }

    public class Crop : Building
    {
        public float GrowSpeed;
        public float SeedVal;
        public float GrowVal;
        public float HarvestVal;

        private PlantStatus PlantState { get; set; }
        private float Progress { get; set; }
        private Animator _animator;
        private static readonly int Grow = Animator.StringToHash("Grow");
        private static readonly int StartGrow = Animator.StringToHash("StartGrow");
        private static readonly int StartHarvest = Animator.StringToHash("StartHarvest");
        private static readonly int EndHarvest = Animator.StringToHash("EndHarvest");

        protected override void Awake()
        {
            base.Awake();
            _animator = GetComponentInChildren<Animator>();
        }

        public override void OnSpawn()
        {
            base.OnSpawn();
            SetBuildingState(WorkState.Done);
            _animator.SetFloat(Grow, 0);
        }

        public override void FixedTick(float deltaTime)
        {
            base.FixedTick(deltaTime);
            switch (PlantState)
            {
                case PlantStatus.Idle:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > SeedVal)
                    {
                        SetCropState(PlantStatus.Grow);
                    }

                    break;
                case PlantStatus.Grow:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > GrowVal)
                    {
                        SetCropState(PlantStatus.Mature);
                    }

                    break;
                case PlantStatus.Mature:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > HarvestVal)
                    {
                        SetCropState(PlantStatus.Harvest);
                    }

                    break;
            }
        }


        private void SetCropState(PlantStatus status)
        {
            PlantState = status;
            switch (status)
            {
                case PlantStatus.Idle:
                    Progress = 0;
                    break;
                case PlantStatus.Grow:
                    _animator.SetTrigger(StartGrow);
                    Progress = 0;
                    break;
                case PlantStatus.Mature:
                    Progress = 0;
                    break;
                case PlantStatus.Harvest:
                    _animator.SetTrigger(StartHarvest);
                    SetBuildingState(WorkState.Idle);
                    break;
            }
        }

        protected override void WorkDone()
        {
            base.WorkDone();
            Debug.Log("OnWorkDone");
            _animator.SetTrigger(EndHarvest);
            SetCropState(PlantStatus.Mature);
        }

        public override void Update()
        {
            base.Update();
            switch (PlantState)
            {
                case PlantStatus.Grow:
                    var grow = Progress / GrowVal;
                    _animator.SetFloat(Grow, grow);
                    break;
            }
        }
    }
}