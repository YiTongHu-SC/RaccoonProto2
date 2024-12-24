using System;
using Lean.Pool;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ThanksContent : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI TextContent;

        public void SetContent(string content)
        {
            TextContent.text = content;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}