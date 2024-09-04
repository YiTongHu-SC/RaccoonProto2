using System;
using UnityEngine;

namespace UI
{
    public class SoundSettingUI : MonoBehaviour
    {
        [SerializeField] private GameObject Other;
        [SerializeField] private GameObject Panel;
        [SerializeField] private GameObject Content;

        private bool _isEnable;

        private void Start()
        {
            SetEnable(false);
        }

        public void TriggerOpen()
        {
            SetEnable(!_isEnable);
        }

        private void SetEnable(bool enable)
        {
            _isEnable = enable;
            Panel.SetActive(enable);
            Content.SetActive(enable);
            Other.SetActive(!enable);
        }
    }
}