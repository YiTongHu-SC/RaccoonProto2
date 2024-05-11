using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public enum PlantStatus
    {
        Seed,
        Grow,
        Ripe,
        Done
    }

    public class Plantable : WorkComponent
    {
        public float GrowSpeed;
        public float SeedTime;
        public float GrowTime;
        public PlantStatus PlantState { get; set; }
        private float Progress { get; set; }

        public override void SetOwner(Work owner)
        {
            base.SetOwner(owner);
            Owner.OnWorkDone += OnWorkDone;
        }

        public override void ResetComponent()
        {
            base.ResetComponent();
            SetState(PlantStatus.Seed);
        }

        public void FixedTick(float deltaTime)
        {
            switch (PlantState)
            {
                case PlantStatus.Seed:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > SeedTime)
                    {
                        PlantState = PlantStatus.Grow;
                        Progress = 0;
                    }

                    break;
                case PlantStatus.Grow:
                    Progress += deltaTime * GrowSpeed;
                    if (Progress > GrowTime)
                    {
                        PlantState = PlantStatus.Ripe;
                    }

                    break;
            }
        }

        private void SetState(PlantStatus status)
        {
            PlantState = status;
            switch (status)
            {
                case PlantStatus.Seed:
                case PlantStatus.Grow:
                    Progress = 0;
                    break;
                case PlantStatus.Ripe:
                    Owner.SetState(WorkState.Idle);
                    break;
            }
        }

        private void OnWorkDone()
        {
            Debug.Log("OnWorkDone");
            Owner.DespawnSelf();
        }
    }
}