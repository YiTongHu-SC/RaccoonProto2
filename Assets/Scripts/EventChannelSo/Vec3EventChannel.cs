using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class Vec3EventChannel
    {
        public UnityAction<Vector3> EventRaised;

        public void RaiseEvent(Vector3 val)
        {
            EventRaised?.Invoke(val);
        }
    }
}