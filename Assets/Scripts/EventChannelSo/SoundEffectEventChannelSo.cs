using Raccoon.Core;
using UnityEngine.Events;

namespace Matrix.Events
{
    public class SoundEffectEventChannelSo
    {
        public UnityAction<SoundType> EventRaised;

        public void RaiseEvent(SoundType val)
        {
            EventRaised?.Invoke(val);
        }
    }
}