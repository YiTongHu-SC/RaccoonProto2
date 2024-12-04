using System;
using FMODUnity;
using UnityEngine;

namespace GameTest
{
    public class TestSetSoundParameter : MonoBehaviour
    {
        public string Name;
        [Range(0, 1)] public float Value;
        public StudioEventEmitter Sound;

        private void Start()
        {
            Sound.Play();
        }

        private void Update()
        {
            Sound.EventInstance.setParameterByName(Name, Value);
        }
    }
}