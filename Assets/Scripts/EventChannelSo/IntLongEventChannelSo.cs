using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "IntLongEventChannelSo", menuName = "Events/IntLongEventChannelSo", order = 0)]
    public class IntLongEventChannelSo : ScriptableObject
    {
        public UnityAction<int, long> EventRaised;

        public void RaiseEvent(int val, long num)
        {
            EventRaised?.Invoke(val, num);
        }
    }
}