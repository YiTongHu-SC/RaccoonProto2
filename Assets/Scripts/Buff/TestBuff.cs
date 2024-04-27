using UnityEngine;

namespace Buff
{
    public class TestBuff : Buff
    {
        protected override void Perform()
        {
            Debug.Log("TestBuff Perform");
            base.Perform();
        }
    }
}