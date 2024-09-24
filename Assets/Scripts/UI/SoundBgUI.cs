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

        private void OnEnable()
        {
            ShowVolume();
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