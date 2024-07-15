using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "StrEventChannelSo", menuName = "Events/StrEventChannelSo", order = 0)]
    public class StrEventChannelSo : ScriptableObject
    {
        public UnityAction<string> EventRaised;

        public void RaiseEvent(string val)
        {
            EventRaised?.Invoke(val);
        }
    }
}