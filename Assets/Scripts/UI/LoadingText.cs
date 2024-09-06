using System;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace UI
{
    public class LoadingText : MonoBehaviour
    {
        private Localize _loading;
        public float Interval = 0.5f;
        private float _timer;
        private int _iter;

        private void Awake()
        {
            _loading = GetComponent<Localize>();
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
                        _loading.Term = "UI_Loading_0";
                        break;
                    case 2:
                        _loading.Term = "UI_Loading_1";
                        break;
                    case 3:
                        _loading.Term = "UI_Loading_2";
                        break;
                    case 4:
                        _loading.Term = "UI_Loading_2";
                        _iter = 0;
                        break;
                }
            }
        }
    }
}