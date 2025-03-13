using Raccoon.Core;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class CellHoldEventChannel 
    {
        public UnityAction<CellHold> EventRaised;

        public void RaiseEvent(CellHold val)
        {
            EventRaised?.Invoke(val);
        }
    }
}