using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "Int2EventChannelSo", menuName = "Events/Int2EventChannelSo", order = 0)]
    public class Int2EventChannelSo : ScriptableObject
    {
        public UnityAction<int, int> EventRaised;

        public void RaiseEvent(int val, int val2)
        {
            EventRaised?.Invoke(val, val2);
        }
    }
}