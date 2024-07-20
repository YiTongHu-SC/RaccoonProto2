using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinsCostUI : MonoBehaviour
    {
        private TextMeshProUGUI _textMeshProUGUI;

        private void Awake()
        {
            _textMeshProUGUI = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void SetCoins(int num)
        {
            _textMeshProUGUI.text = num.ToString();
        }
    }
}