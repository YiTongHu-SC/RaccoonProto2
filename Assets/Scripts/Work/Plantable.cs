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

    public class Plantable : WorkComponent
    {
        public float GrowSpeed;
        public float SeedVal;
        public float GrowVal;
        public float HarvestVal;

        public PlantStatus PlantState { get; set; }
        private float Progress { get; set; }
        private Animator _animator;
        private static readonly int Grow = Animator.StringToHash("Grow");
        private static readonly int StartGrow = Animator.StringToHash("StartGrow");
        private static readonly int StartHarvest = Animator.StringToHash("StartHarvest");
        private static readonly int EndHarvest = Animator.StringToHash("EndHarvest");

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        public override void SetOwner(Work owner)
        {
            base.SetOwner(owner);
            Owner.OnWorkDone += OnWorkDone;
        }

        public override void ResetComponent()
        {
            base.ResetComponent();
            SetState(PlantStatus.Idle);
            Owner.SetState(WorkState.Done);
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
                        SetState(PlantStatus.Grow);
                    }

                    break;
                case PlantStatus.Grow:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > GrowVal)
                    {
                        SetState(PlantStatus.Mature);
                    }

                    break;
                case PlantStatus.Mature:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > HarvestVal)
                    {
                        SetState(PlantStatus.Harvest);
                    }

                    break;
            }
        }


        private void SetState(PlantStatus status)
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
                    Owner.SetState(WorkState.Idle);
                    break;
            }
        }

        private void OnWorkDone()
        {
            Debug.Log("OnWorkDone");
            _animator.SetTrigger(EndHarvest);
            SetState(PlantStatus.Mature);
        }

        private void Update()
        {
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