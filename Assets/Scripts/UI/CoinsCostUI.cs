using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinsCostUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI CoinsText;

        private long Cost { get; set; }

        public void SetCoins(long cost)
        {
            Cost = cost;
            CoinsText.text = Cost.ToString("F0");
        }

        private void Update()
        {
            CoinsText.color = Cost > GameData.Instance.Coins
                ? GameConfig.Instance.RedColor
                : GameConfig.Instance.GreenColor;
        }
    }
}