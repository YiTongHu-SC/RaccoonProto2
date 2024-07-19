using Raccoon.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "CellHoldEventChannelSo", menuName = "Events/CellHoldEventChannelSo", order = 0)]
    public class CellHoldEventChannelSo : ScriptableObject
    {
        public UnityAction<CellHold> EventRaised;

        public void RaiseEvent(CellHold val)
        {
            EventRaised?.Invoke(val);
        }
    }
}