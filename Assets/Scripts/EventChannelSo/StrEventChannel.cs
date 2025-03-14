using UnityEngine.Events;

namespace Matrix.Events
{
    public class StrEventChannel
    {
        public UnityAction<string> EventRaised;

        public void RaiseEvent(string val)
        {
            EventRaised?.Invoke(val);
        }
    }
}