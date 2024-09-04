using System;
using TMPro;
using UnityEngine;

namespace UI
{
    public class LoadingText : MonoBehaviour
    {
        public string MainText = "加载中";
        public float Interval = 0.5f;
        private TextMeshProUGUI _textMeshProUGUI;
        private float _timer;
        private int _iter;

        private void Awake()
        {
            _textMeshProUGUI = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            _timer = 0;
            _iter = 0;
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer > Interval)
            {
                _timer = 0;
                _iter += 1;
                switch (_iter)
                {
                    case 0:
                        break;
                    case 1:
                        _textMeshProUGUI.text = $"{MainText}.";
                        break;
                    case 2:
                        _textMeshProUGUI.text = $"{MainText}..";
                        break;
                    case 3:
                        _textMeshProUGUI.text = $"{MainText}...";
                        break;
                    case 4:
                        _textMeshProUGUI.text = $"{MainText}...";
                        _iter = 0;
                        break;
                }
            }
        }
    }
}