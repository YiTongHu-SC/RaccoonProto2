using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class LongEventChannel 
    {
        public UnityAction<long> EventRaised;

        public void RaiseEvent(long num)
        {
            EventRaised?.Invoke(num);
        }
    }
}