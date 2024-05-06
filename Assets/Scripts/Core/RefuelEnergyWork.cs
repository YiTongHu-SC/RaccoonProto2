using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class RefuelEnergyWork : WorkAbleObject
    {
        public int AddEnergy = 100;

        public override void Awake()
        {
            base.Awake();
            GameData.Instance.RefuelEnergyWork = this;
        }

        public override void Perform()
        {
            base.Perform();
            Owner.EnergyComponent.AddEnergy(AddEnergy);
        }
    }
}