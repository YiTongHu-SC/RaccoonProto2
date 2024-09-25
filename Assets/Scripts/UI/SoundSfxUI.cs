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

        private void OnEnable()
        {
            ShowVolume();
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