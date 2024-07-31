using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class BloodImage : MonoBehaviour
    {
        private Slider _bloodSlider;
        private RawImage _image;

        private void Awake()
        {
            _bloodSlider = transform.parent.GetComponent<Slider>();
            _image = GetComponent<RawImage>();
        }

        private void Update()
        {
            // float value = _bloodSlider.value;
            _image.uvRect = new Rect(0, 0, _bloodSlider.value, 1);
        }
    }
}