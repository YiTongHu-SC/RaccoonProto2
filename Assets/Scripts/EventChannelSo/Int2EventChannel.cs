using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class Int2EventChannel
    {
        public UnityAction<int, int> EventRaised;

        public void RaiseEvent(int val, int val2)
        {
            EventRaised?.Invoke(val, val2);
        }
    }
}