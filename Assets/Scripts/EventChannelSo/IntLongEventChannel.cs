using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class IntLongEventChannel
    {
        public UnityAction<int, long> EventRaised;

        public void RaiseEvent(int val, long num)
        {
            EventRaised?.Invoke(val, num);
        }
    }
}