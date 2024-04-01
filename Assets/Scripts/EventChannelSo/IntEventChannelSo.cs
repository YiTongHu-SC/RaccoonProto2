using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "IntEventChannelSo", menuName = "Events/IntEventChannelSo", order = 0)]
    public class IntEventChannelSo : ScriptableObject
    {
        public UnityAction<int> EventRaised;

        public void RaiseEvent(int val)
        {
            EventRaised?.Invoke(val);
        }
    }
}