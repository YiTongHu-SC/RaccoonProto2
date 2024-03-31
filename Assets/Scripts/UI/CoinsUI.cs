using System;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace UI
{
    public class CoinsUI : MonoBehaviour
    {
        private TextMeshProUGUI _textMesh;

        private void Awake()
        {
            _textMesh = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Start()
        {
            RefreshCoins();
        }

        private void Update()
        {
            RefreshCoins();
        }

        private void RefreshCoins()
        {
            _textMesh.text = GameData.Instance.Coins.ToString();
        }
    }
}