using Raccoon.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Matrix.Events
{
    [CreateAssetMenu(fileName = "SoundEffectEventChannelSo", menuName = "Events/SoundEffectEventChannelSo", order = 0)]
    public class SoundEffectEventChannelSo : ScriptableObject
    {
        public UnityAction<SoundType> EventRaised;

        public void RaiseEvent(SoundType val)
        {
            EventRaised?.Invoke(val);
        }
    }
}