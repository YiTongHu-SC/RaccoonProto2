using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Raccoon.Core
{
    public class BloomVolumeController : MonoBehaviour
    {
        public float LifeTime = 1;
        public float BloomThreshold;
        public float MaxIntensity;
        public AnimationCurve BloomIntensity;
        public Volume BloomVolume;
        private VolumeProfile _volumeProfile;
        private Bloom _bloom;
        private float _timer;

        private void Awake()
        {
            _volumeProfile = Instantiate(BloomVolume.profile);
            BloomVolume.profile = _volumeProfile;
        }

        private void Start()
        {
            _timer = 0;
            _volumeProfile.TryGet(out Bloom bloom);
            _bloom = bloom;
            _bloom.threshold.value = BloomThreshold;
        }

        private void OnEnable()
        {
            _timer = 0;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            _bloom.intensity.value = MaxIntensity * BloomIntensity.Evaluate(_timer / LifeTime);
        }
    }
}