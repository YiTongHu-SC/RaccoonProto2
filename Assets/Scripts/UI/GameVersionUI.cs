using System;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GameVersionUI : MonoBehaviour
    {
        private TextMeshProUGUI _versionText;

        private void Awake()
        {
            _versionText = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Start()
        {
            _versionText.text = $"game_version_{Application.version}";
            Debug.Log($"{_versionText.text}");
        }
    }
}