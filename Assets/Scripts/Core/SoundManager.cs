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
        public bool IsBgSoundOn { get; private set; }
        public bool IsSfxSoundOn { get; private set; }
        public float BgVolume { get; private set; }
        public float SfxVolume { get; private set; }


        public void LoadSound()
        {
            if (PlayerPrefs.HasKey("HasLoadGame"))
            {
                IsBgSoundOn = PlayerPrefs.GetInt("IsBgSoundOn", 1) == 1;
                IsSfxSoundOn = PlayerPrefs.GetInt("IsSfxSoundOn", 1) == 1;
                BgVolume = PlayerPrefs.GetFloat("BgVolume", 0.5f);
                SfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.5f);
            }
            else
            {
                IsBgSoundOn = true;
                IsSfxSoundOn = true;
                BgVolume = 0.5f;
                SfxVolume = 0.5f;
            }

            PlayMain();
        }

        public void SaveSound()
        {
            PlayerPrefs.SetInt("IsBgSoundOn", IsBgSoundOn ? 1 : 0);
            PlayerPrefs.SetInt("IsSfxSoundOn", IsSfxSoundOn ? 1 : 0);
            PlayerPrefs.SetFloat("BgVolume", BgVolume);
            PlayerPrefs.SetFloat("SfxVolume", SfxVolume);
        }

        public void SetEnable(bool enable)
        {
            if (enable)
            {
                GameEvent.Instance.SoundEffectEvent.EventRaised += PlayUI;
                GameEvent.Instance.OnPlayPlaceEvent.EventRaised += PlayPlace;
                GameEvent.Instance.OnPlayStartEvent.EventRaised += PlayAmbience;
            }
            else
            {
                GameEvent.Instance.SoundEffectEvent.EventRaised -= PlayUI;
                GameEvent.Instance.OnPlayPlaceEvent.EventRaised -= PlayPlace;
                GameEvent.Instance.OnPlayStartEvent.EventRaised -= PlayAmbience;
            }
        }

        private void PlayUI(SoundType soundType)
        {
            if (!IsSfxSoundOn) return;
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

        private void PlayAmbience()
        {
            Main.Stop();
            Play.Play();
            SetBgVolume(BgVolume);
            SetSfxVolume(SfxVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
        }

        public void PlayPlace()
        {
            var c = Random.Range(0, 4);
            Work.SetParameter("Place", c);
            Work.Play();
            Work.EventInstance.setVolume(SfxVolume);
        }

        public void EnableBgSound(bool isSoundOn)
        {
            var s = isSoundOn ? BgVolume : 0;
            IsBgSoundOn = isSoundOn;
            Main.EventInstance.setVolume(s);
            Play.EventInstance.setVolume(s);
        }

        public void SetBgVolume(float volume)
        {
            BgVolume = volume;
            Main.EventInstance.setVolume(volume);
            Play.EventInstance.setVolume(volume);
        }

        public void EnableSfxSound(bool isSoundOn)
        {
            IsSfxSoundOn = isSoundOn;
        }

        public void SetSfxVolume(float volume)
        {
            SfxVolume = volume;
        }

        public void PlayMain()
        {
            Main.Play();
            Play.Stop();
            SetBgVolume(BgVolume);
            SetSfxVolume(SfxVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
        }
    }
}