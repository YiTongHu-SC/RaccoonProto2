using System;
using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class Vec2EventChannel
    {
        public UnityAction<Vector2> EventRaised;

        public void RaiseEvent(Vector2 val)
        {
            EventRaised?.Invoke(val);
        }
    }
}