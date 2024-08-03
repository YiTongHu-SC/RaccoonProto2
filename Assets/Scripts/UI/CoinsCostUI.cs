using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinsCostUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI CoinsText;

        private int Cost { get; set; }

        public void SetCoins(int cost)
        {
            Cost = cost;
            CoinsText.text = Cost.ToString();
        }

        private void Update()
        {
            CoinsText.color = Cost > GameData.Instance.Coins
                ? GameConfig.Instance.RedColor
                : GameConfig.Instance.GreenColor;
        }
    }
}