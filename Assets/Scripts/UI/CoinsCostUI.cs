using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinsCostUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI CoinsText;

        public void SetCoins(int num)
        {
            CoinsText.text = num.ToString();
        }
    }
}