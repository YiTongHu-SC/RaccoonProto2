using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using FMODUnity;
using Raccoon.Singletons;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public enum SoundType
    {
        UI,
        Building,
        Crop,
        Error
    }

    public class SoundManager : MonoBehaviour
    {
        public StudioEventEmitter Main;
        public StudioEventEmitter Play;
        public StudioEventEmitter ClickUI;
        public StudioEventEmitter ClickUIBuilding;
        public StudioEventEmitter ClickUICrop;
        public StudioEventEmitter ClickUIError;
        public StudioEventEmitter Work;
        private float _currentBgVolume;
        public int BgVolumeInt { get; private set; }
        private float BgVolume => Mathf.Clamp01((float)BgVolumeInt / 5);
        public int SfxVolumeInt { get; private set; }
        public int SfxVolumeIntBuffer { get; private set; }
        private float SfxVolume => Mathf.Clamp01((float)SfxVolumeInt / 5);

        private void Start()
        {
            Main.Play();
            Play.Stop();
            BgVolumeInt = 3;
            SfxVolumeInt = 3;
            SfxVolumeIntBuffer = SfxVolumeInt;
            Main.EventInstance.setVolume(BgVolume);
            Play.EventInstance.setVolume(BgVolume);
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.O))
            {
                Main.EventInstance.getVolume(out _currentBgVolume);
                _currentBgVolume -= 0.1f;
                _currentBgVolume = Mathf.Clamp01(_currentBgVolume);
                Main.EventInstance.setVolume(_currentBgVolume);
                Play.EventInstance.setVolume(_currentBgVolume);
            }
            else if (Input.GetKeyDown(KeyCode.P))
            {
                Main.EventInstance.getVolume(out _currentBgVolume);
                _currentBgVolume += 0.1f;
                _currentBgVolume = Mathf.Clamp01(_currentBgVolume);
                Main.EventInstance.setVolume(_currentBgVolume);
                Play.EventInstance.setVolume(_currentBgVolume);
            }
#endif
        }

        public void SetEnable(bool enable)
        {
            if (enable)
            {
                GameEvent.Instance.SoundEffectEvent.EventRaised += PlayUI;
                GameEvent.Instance.OnPlayPlaceEvent.EventRaised += PlayPlace;
                GameEvent.Instance.GameStartEvent.EventRaised += PlayBg;
            }
            else
            {
                GameEvent.Instance.SoundEffectEvent.EventRaised -= PlayUI;
                GameEvent.Instance.OnPlayPlaceEvent.EventRaised -= PlayPlace;
                GameEvent.Instance.GameStartEvent.EventRaised -= PlayBg;
            }
        }

        private void OnEnable()
        {
        }

        private void OnDisable()
        {
        }

        private void PlayUI(SoundType soundType)
        {
            switch (soundType)
            {
                case SoundType.UI:
                    ClickUI.Play();
                    ClickUI.EventInstance.setVolume(SfxVolume);
                    break;
                case SoundType.Building:
                    ClickUIBuilding.Play();
                    ClickUIBuilding.EventInstance.setVolume(SfxVolume);
                    break;
                case SoundType.Crop:
                    ClickUICrop.Play();
                    ClickUICrop.EventInstance.setVolume(SfxVolume);
                    break;
                case SoundType.Error:
                    ClickUIError.Play();
                    ClickUIError.EventInstance.setVolume(SfxVolume);
                    break;
            }
        }

        public void PlayBg()
        {
            Main.Stop();
            Play.Play();
        }

        public void PlayPlace()
        {
            var c = Random.Range(0, 4);
            Work.SetParameter("Place", c);
            Work.Play();
            Work.EventInstance.setVolume(SfxVolume);
        }

        public void SetBgSound(bool isSoundOn)
        {
            var s = isSoundOn ? BgVolume : 0;
            Main.EventInstance.setVolume(s);
            Play.EventInstance.setVolume(s);
        }

        public void SetSfxSound(bool isSoundOn)
        {
            SfxVolumeInt = isSoundOn ? SfxVolumeIntBuffer : 0;
        }

        public void BgVolumePlus()
        {
            BgVolumeInt += 1;
            BgVolumeInt = Mathf.Clamp(BgVolumeInt, 0, 5);
            Main.EventInstance.setVolume(BgVolume);
            Play.EventInstance.setVolume(BgVolume);
        }

        public void BgVolumeMinus()
        {
            BgVolumeInt -= 1;
            BgVolumeInt = Mathf.Clamp(BgVolumeInt, 0, 5);
            Main.EventInstance.setVolume(BgVolume);
            Play.EventInstance.setVolume(BgVolume);
        }

        public void SfxVolumeMinus()
        {
            SfxVolumeInt -= 1;
            SfxVolumeInt = Mathf.Clamp(SfxVolumeInt, 0, 5);
            SfxVolumeIntBuffer = SfxVolumeInt;
        }

        public void SfxVolumePlus()
        {
            SfxVolumeInt += 1;
            SfxVolumeInt = Mathf.Clamp(SfxVolumeInt, 0, 5);
            SfxVolumeIntBuffer = SfxVolumeInt;
        }
    }
}