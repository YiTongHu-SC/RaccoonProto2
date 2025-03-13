using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class IntEventChannel
    {
        public UnityAction<int> EventRaised;

        public void RaiseEvent(int val)
        {
            EventRaised?.Invoke(val);
        }
    }
}