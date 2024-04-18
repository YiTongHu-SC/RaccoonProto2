using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "FloatEventChannelSo", menuName = "Events/FloatEventChannelSo", order = 0)]
    public class FloatEventChannelSo : ScriptableObject
    {
        public UnityAction<float> EventRaised;

        public void RaiseEvent(float val)
        {
            EventRaised?.Invoke(val);
        }
    }
}