using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "LongEventChannelSo", menuName = "Events/LongEventChannelSo", order = 0)]
    public class LongEventChannelSo : ScriptableObject
    {
        public UnityAction<long> EventRaised;

        public void RaiseEvent(long num)
        {
            EventRaised?.Invoke(num);
        }
    }
}