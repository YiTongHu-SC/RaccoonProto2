using Raccoon.Singletons;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CoinsTaskProgress : MonoBehaviour
    {
        [SerializeField] private Image Image;

        private int Cost { get; set; }
        private float Progress { get; set; }

        public void SetCoins(int val)
        {
            Cost = val;
        }

        private void Update()
        {
            Progress = (float)GameData.Instance.Coins / Cost;
            Progress = Mathf.Clamp01(Progress);
            Image.fillAmount = Progress;
        }
    }
}