using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    [ExecuteAlways]
    public class LoadGameContentUI : MonoBehaviour
    {
        [SerializeField] private float ContentHeight;
        private RectTransform _rectTransform;
        // private LoadGameSocketUI[] _loadGameSocketUis;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        private void Update()
        {
            var sizeDelta = _rectTransform.sizeDelta;
            sizeDelta.y = ContentHeight * _rectTransform.childCount;
            _rectTransform.sizeDelta = sizeDelta;
        }
    }
}