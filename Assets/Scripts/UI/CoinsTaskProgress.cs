using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CoinsTaskProgress : MonoBehaviour
    {
        [SerializeField] private Image Image;
        private Material _material;
        private static readonly int FlickerFreq = Shader.PropertyToID("_FlickerFreq");
        private ulong Cost { get; set; }
        private float Progress { get; set; }
        private bool _enableFlicker;

        private void Awake()
        {
            _material = Instantiate(Image.material);
            Image.material = _material;
        }

        private void Start()
        {
            _enableFlicker = false;
            _material.SetFloat(FlickerFreq, _enableFlicker ? 12 : 0);
        }

        public void SetCoins(ulong val)
        {
            Cost = val;
        }

        private void Update()
        {
            Progress = (float)GameData.Instance.Coins / Cost;
            Progress = Mathf.Clamp01(Progress);
            Image.fillAmount = Progress;
            EnableFlicker(GameData.Instance.Coins >= Cost);
        }

        private void EnableFlicker(bool enable)
        {
            if (_enableFlicker == enable) return;
            _enableFlicker = enable;
            _material.SetFloat(FlickerFreq, _enableFlicker ? 12 : 0);
        }
    }
}