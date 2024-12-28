using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SoundSfxUI : MonoBehaviour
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
            EnableSound(!GameData.Instance.SoundManager.IsSfxSoundOn);
        }

        private void ShowVolume()
        {
            Slider.value = GameData.Instance.SoundManager.SfxVolume;
            EnableSound(GameData.Instance.SoundManager.IsSfxSoundOn);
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

            GameData.Instance.SoundManager.SetSfxVolume(volume);
        }

        private void EnableSound(bool enable)
        {
            GameData.Instance.SoundManager.EnableSfxSound(enable);
            MuteSurface.SetActive(!enable);
        }
    }
}