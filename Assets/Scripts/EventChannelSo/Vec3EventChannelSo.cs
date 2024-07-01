using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "Vec3EventChannelSo", menuName = "Events/Vec3EventChannelSo", order = 0)]
    public class Vec3EventChannelSo : ScriptableObject
    {
        public UnityAction<Vector3> EventRaised;

        public void RaiseEvent(Vector3 val)
        {
            EventRaised?.Invoke(val);
        }
    }
}