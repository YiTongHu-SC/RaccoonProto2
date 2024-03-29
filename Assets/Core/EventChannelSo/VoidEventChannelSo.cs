using Matrix;
using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "VoidEventChannelSo", menuName = "Events/VoidEventChannelSo", order = 0)]
    public class VoidEventChannelSo : ScriptableObject
    {
        public UnityAction EventRaised;
        public void RaiseEvent()
        {
            EventRaised?.Invoke();
        }
    }
}