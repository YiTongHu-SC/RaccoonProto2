using UnityEngine.Events;

namespace Matrix.Events
{
    public class VoidEventChannel
    {
        public UnityAction EventRaised;
        public void RaiseEvent()
        {
            EventRaised?.Invoke();
        }
    }
}