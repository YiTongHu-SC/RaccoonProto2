using Core;
using UnityEngine;

namespace Buff
{
    public class TestBuff : Buff
    {
        private HungerAbility _hungerAbility;

        public override void Init()
        {
            base.Init();
            _hungerAbility = Owner.FindAbility<HungerAbility>();
        }

        protected override void Perform()
        {
            Debug.Log("TestBuff Perform");
            _hungerAbility.AddSatiety(10);
            base.Perform();
        }
    }
}