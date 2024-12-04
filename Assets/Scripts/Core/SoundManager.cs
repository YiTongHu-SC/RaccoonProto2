using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using DG.Tweening;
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
        public float OceanInterval = 6;
        public float PlayMusicInterval = 6;
        public StudioEventEmitter Main;
        public StudioEventEmitter Play;
        public StudioEventEmitter ClickAnimal;
        public StudioEventEmitter ClickUI;
        public StudioEventEmitter ClickUIBuilding;
        public StudioEventEmitter ClickUICrop;
        public StudioEventEmitter ClickUIError;
        public StudioEventEmitter Work;
        public StudioEventEmitter Rain;
        public StudioEventEmitter Thunder;
        public StudioEventEmitter Ocean;
        public StudioEventEmitter OceanBg;
        public bool IsBgSoundOn { get; private set; }
        public bool IsSfxSoundOn { get; private set; }
        public float BgVolume { get; private set; }
        public float SfxVolume { get; private set; }
        private float OceanTimer { get; set; }
        private float BgTimer { get; set; }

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
            BgTimer = 0;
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
                GameEvent.Instance.RainStartEvent.EventRaised += OnRainStart;
                GameEvent.Instance.RainStopEvent.EventRaised += OnRainStop;
                GameEvent.Instance.ThunderEvent.EventRaised += PlayThunder;
                GameEvent.Instance.OnClickAnimalEvent.EventRaised += PlayClickAnimal;
            }
            else
            {
                GameEvent.Instance.SoundEffectEvent.EventRaised -= PlayUI;
                GameEvent.Instance.OnPlayPlaceEvent.EventRaised -= PlayPlace;
                GameEvent.Instance.OnPlayStartEvent.EventRaised -= PlayAmbience;
                GameEvent.Instance.RainStartEvent.EventRaised -= OnRainStart;
                GameEvent.Instance.RainStopEvent.EventRaised -= OnRainStop;
                GameEvent.Instance.ThunderEvent.EventRaised -= PlayThunder;
                GameEvent.Instance.OnClickAnimalEvent.EventRaised -= PlayClickAnimal;
            }
        }

        private void PlayThunder()
        {
            if (!IsBgSoundOn) return;
            Thunder.Play();
            Thunder.EventInstance.setVolume(BgVolume);
        }

        private void Update()
        {
            if (!IsBgSoundOn) return;
            OceanTimer += Time.deltaTime * Random.Range(0.8f, 1.2f);
            if (OceanTimer > OceanInterval)
            {
                OceanTimer = 0;
                Ocean.Play();
                Ocean.EventInstance.setVolume(BgVolume);
            }

            BgTimer += Time.deltaTime;
            if (BgTimer > PlayMusicInterval)
            {
                BgTimer = 0;
                Play.EventInstance.getParameterByName("PlayBackGroundParameter", out float playValue);
                if (playValue is > 0.5f and < 1.5f)
                {
                    if (Random.value > 0.5f)
                    {
                        Play.EventInstance.setParameterByName("PlayBackGroundParameter", 2);
                    }
                    else
                    {
                        Play.EventInstance.setParameterByName("PlayBackGroundParameter", 0);
                    }
                }
                else
                {
                    Play.EventInstance.setParameterByName("PlayBackGroundParameter", 1);
                }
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
            Rain.Play();
            SetBgVolume(BgVolume);
            SetSfxVolume(SfxVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
        }

        private void PlayClickAnimal()
        {
            ClickAnimal.Play();
            ClickAnimal.EventInstance.setVolume(SfxVolume);
        }

        private void PlayPlace()
        {
            Work.Play();
            Work.EventInstance.setVolume(SfxVolume);
        }

        public void EnableBgSound(bool isSoundOn)
        {
            var s = isSoundOn ? BgVolume : 0;
            IsBgSoundOn = isSoundOn;
            Main.EventInstance.setVolume(s);
            Play.EventInstance.setVolume(s);
            Rain.EventInstance.setVolume(s);
            OceanBg.EventInstance.setVolume(s);
        }

        public void SetBgVolume(float volume)
        {
            BgVolume = volume;
            Main.EventInstance.setVolume(volume);
            Play.EventInstance.setVolume(volume);
            Rain.EventInstance.setVolume(volume);
            OceanBg.EventInstance.setVolume(volume);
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
            OceanBg.Play();
            Main.Play();
            Play.Stop();
            Rain.Stop();
            SetBgVolume(BgVolume);
            SetSfxVolume(SfxVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
        }

        private void SetRainSound(float rainVal)
        {
            Rain.EventInstance.setParameterByName("Rain", rainVal);
        }

        private void OnRainStart()
        {
            DOTween.To(() =>
                {
                    Rain.EventInstance.getParameterByName("Rain", out float rainVal);
                    return rainVal;
                }
                , SetRainSound, 1, 5);
        }

        private void OnRainStop()
        {
            DOTween.To(() =>
                {
                    Rain.EventInstance.getParameterByName("Rain", out float rainVal);
                    return rainVal;
                }
                , SetRainSound, 0, 2);
        }
    }
}