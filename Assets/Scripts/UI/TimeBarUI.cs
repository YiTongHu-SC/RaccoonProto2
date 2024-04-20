using System;
using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class TimeBarUI : MonoBehaviour
    {
        [SerializeField] private RectTransform PointerRect;

        private void Update()
        {
            var pos = PointerRect.anchoredPosition;
            pos.x = 500f * GameData.Instance.TimeProgress;
            PointerRect.anchoredPosition = pos;
        }
    }
}