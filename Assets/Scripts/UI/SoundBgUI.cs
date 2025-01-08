using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SoundBgUI : MonoBehaviour
    {
        public Slider Slider;
        public GameObject MuteSurface;
        private float _timer;
        private bool IgnoreSoundSwitch { get; set; }

        private void OnEnable()
        {
            _timer = 0;
            IgnoreSoundSwitch = true;
            ShowVolume();
        }

        private void Update()
        {
            if (!IgnoreSoundSwitch) return;
            _timer += Time.deltaTime;
            if (_timer > 0.2f)
            {
                IgnoreSoundSwitch = false;
            }
        }

        public void MuteSound()
        {
            EnableSound(!GameData.Instance.SoundManager.IsBgSoundOn);
        }

        private void ShowVolume()
        {
            Slider.value = GameData.Instance.SoundManager.BgVolume;
            EnableSound(GameData.Instance.SoundManager.IsBgSoundOn);
        }

        public void UpdateVolume()
        {
            if (IgnoreSoundSwitch) return;
            var volume = Slider.value;
            if (volume < RaccoonMath.Epsilon)
            {
                volume = 0;
                Slider.value = volume;
                EnableSound(false);
            }
            else
            {
                EnableSound(true);
            }

            GameData.Instance.SoundManager.SetBgVolume(volume);
        }

        private void EnableSound(bool enable)
        {
            GameData.Instance.SoundManager.EnableBgSound(enable);
            MuteSurface.SetActive(!enable);
        }
    }
}