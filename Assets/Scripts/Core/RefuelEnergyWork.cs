using Raccoon.Singletons;
using UnityEngine;

namespace Core
{
    public class RefuelEnergyWork : WorkAbleObject
    {
        public int AddHunger = 10;

        public override void Awake()
        {
            base.Awake();
            GameData.Instance.CampFire = this;
        }

        public override void Perform()
        {
            base.Perform();
            Owner.Hunger.AddSatiety(AddHunger);
        }
    }
}