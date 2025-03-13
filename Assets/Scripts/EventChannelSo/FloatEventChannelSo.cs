using UnityEngine.Events;

namespace Matrix.Events
{
    public class FloatEventChannelSo
    {
        public UnityAction<float> EventRaised;

        public void RaiseEvent(float val)
        {
            EventRaised?.Invoke(val);
        }
    }
}