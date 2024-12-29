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
        public bool IsEnvSoundOn { get; private set; }
        public float BgVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public float EnvVolume { get; private set; }
        private float OceanTimer { get; set; }
        private float BgTimer { get; set; }
        private bool IsLostFocusBg { get; set; }
        private bool IsLostFocusSfx { get; set; }
        private bool IsLostFocusEnv { get; set; }

        public void LoadSound()
        {
            IsBgSoundOn = GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.IsBgSoundOn, true);
            IsSfxSoundOn = GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.IsSfxSoundOn, true);
            IsEnvSoundOn = GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.IsEnvSoundOn, true);
            BgVolume = GameData.Instance.SaveManager.Load<float>(RaccoonSaveData.BgVolume,
                GameConfig.Instance.DefaultBgVolume);
            SfxVolume = GameData.Instance.SaveManager.Load<float>(RaccoonSaveData.SfxVolume,
                GameConfig.Instance.DefaultSfxVolume);
            EnvVolume = GameData.Instance.SaveManager.Load<float>(RaccoonSaveData.EnvVolume,
                GameConfig.Instance.DefaultEnvVolume);
            PlayMain();
            BgTimer = 0;
            IsLostFocusBg = false;
            IsLostFocusSfx = false;
            IsLostFocusEnv = false;
        }

        public void SaveSound()
        {
            GameData.Instance.SaveManager.Save(RaccoonSaveData.IsBgSoundOn, IsBgSoundOn);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.IsSfxSoundOn, IsSfxSoundOn);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.IsEnvSoundOn, IsEnvSoundOn);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.BgVolume, BgVolume);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.SfxVolume, SfxVolume);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.EnvVolume, EnvVolume);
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
            if (GameData.Instance.SaveManager.IsAutoMute && !Application.isFocused) return;
            if (!IsEnvSoundOn) return;
            Thunder.Play();
            Thunder.EventInstance.setVolume(EnvVolume);
        }

        private void Update()
        {
            // 失去焦点，静音
            if (GameData.Instance.SaveManager.IsAutoMute && !Application.isFocused)
            {
                if (IsEnvSoundOn)
                {
                    EnableEnvSound(false);
                    IsLostFocusEnv = true;
                }

                if (IsBgSoundOn)
                {
                    EnableBgSound(false);
                    IsLostFocusBg = true;
                }

                if (IsSfxSoundOn)
                {
                    EnableSfxSound(false);
                    IsLostFocusSfx = true;
                }
            }

            // 返回焦点，取消静音
            if (GameData.Instance.SaveManager.IsAutoMute && Application.isFocused)
            {
                if (IsLostFocusEnv)
                {
                    EnableEnvSound(true);
                }

                if (IsLostFocusSfx)
                {
                    EnableSfxSound(true);
                }

                if (IsLostFocusBg)
                {
                    EnableBgSound(true);
                }
            }

            if (GameData.Instance.SaveManager.IsAutoMute && !Application.isFocused) return;
            if (IsEnvSoundOn)
            {
                OceanTimer += Time.deltaTime * Random.Range(0.8f, 1.2f);
                if (OceanTimer > OceanInterval)
                {
                    OceanTimer = 0;
                    Ocean.Play();
                    Ocean.EventInstance.setVolume(EnvVolume);
                }
            }

            if (IsBgSoundOn)
            {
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
        }

        private void PlayUI(SoundType soundType)
        {
            if (GameData.Instance.SaveManager.IsAutoMute && !Application.isFocused) return;
            if (!IsSfxSoundOn) return;
#if UNITY_EDITOR
            Debug.Log($"sound play UI {soundType}");
#endif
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
            OceanBg.Play();
            Main.Stop();
            Play.Play();
            Rain.Play();
            SetBgVolume(BgVolume);
            SetSfxVolume(SfxVolume);
            SetEnvVolume(EnvVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
            EnableEnvSound(IsEnvSoundOn);
        }

        private void PlayClickAnimal()
        {
            if (!IsSfxSoundOn) return;
            ClickAnimal.Play();
            ClickAnimal.EventInstance.setVolume(SfxVolume);
        }

        private void PlayPlace()
        {
#if UNITY_EDITOR
            Debug.Log($"sound PlayPlace");
#endif
            if (!IsSfxSoundOn) return;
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

        public void EnableEnvSound(bool isSoundOn)
        {
            var s = isSoundOn ? BgVolume : 0;
            IsEnvSoundOn = isSoundOn;
            Rain.EventInstance.setVolume(s);
            OceanBg.EventInstance.setVolume(s);
        }

        public void SetEnvVolume(float volume)
        {
            EnvVolume = volume;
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
            SetEnvVolume(EnvVolume);
            EnableBgSound(IsBgSoundOn);
            EnableSfxSound(IsSfxSoundOn);
            EnableEnvSound(IsEnvSoundOn);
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