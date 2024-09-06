using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SoundSfxUI : MonoBehaviour
    {
        // [SerializeField] private GameObject SoundOn;
        // [SerializeField] private GameObject SoundOff;
        [SerializeField] private Slider Slider;
        private bool IsSoundOn { get; set; }

        private void Start()
        {
            IsSoundOn = true;
            // SoundOn.SetActive(IsSoundOn);
            // SoundOff.SetActive(!IsSoundOn);
        }

        public void TriggerSoundSwitch()
        {
            IsSoundOn = !IsSoundOn;
            SetSound(IsSoundOn);
        }

        public void PlusVolume()
        {
            GameData.Instance.SoundManager.SfxVolumePlus();
            SetSound(true);
        }

        public void MinusVolume()
        {
            GameData.Instance.SoundManager.SfxVolumeMinus();
            if (GameData.Instance.SoundManager.SfxVolumeInt == 0)
            {
                SetSound(false);
            }
            else
            {
                SetSound(true);
            }
        }

        private void Update()
        {
            Slider.value = GameData.Instance.SoundManager.SfxVolumeInt;
        }

        private void SetSound(bool enable)
        {
            IsSoundOn = enable;
            // SoundOn.SetActive(enable);
            // SoundOff.SetActive(!enable);
            GameData.Instance.SoundManager.SetSfxSound(enable);
        }
    }
}