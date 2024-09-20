using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ChangeResolutionUI : MonoBehaviour
    {
        [SerializeField] private Toggle ToggleUI;
        [SerializeField] private TMP_Dropdown DropdownUI;
        private bool _isFullScreen;
        private int _resolutionOption;
        private int _width;
        private int _height;

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            _resolutionOption = 0;
            _isFullScreen = true;
            if (PlayerPrefs.HasKey("HasLoadGame"))
            {
                _isFullScreen = PlayerPrefs.GetInt("FullScreen") == 1;
                _resolutionOption = PlayerPrefs.GetInt("ResolutionOption");
                if (_resolutionOption == 0)
                {
                    _width = Screen.width;
                    _height = Screen.height;
                }
                else
                {
                    _width = PlayerPrefs.GetInt("ScreenWidth");
                    _height = PlayerPrefs.GetInt("ScreenHeight");
                }
            }

            ToggleUI.SetIsOnWithoutNotify(_isFullScreen);
            DropdownUI.SetValueWithoutNotify(_resolutionOption);
            PerformSetResolution();
        }

        public void SetFullScreen()
        {
            _isFullScreen = ToggleUI.isOn;
            SetRes();
        }

        public void SetRes()
        {
            _resolutionOption = DropdownUI.value;
            switch (_resolutionOption)
            {
                case 0:
                    // 自适应分辨率
                    _width = Screen.width;
                    _height = Screen.height;
                    Debug.Log($"Set Resolution Auto FullScreen {_isFullScreen}");
                    break;
                case 1:
                    // 3840 * 2160
                    _width = 3840;
                    _height = 2160;
                    Debug.Log($"Set Resolution 3840 * 2160 FullScreen {_isFullScreen}");
                    break;
                case 2:
                    // 2560 * 1440
                    _width = 2560;
                    _height = 1440;
                    Debug.Log($"Set Resolution 2560 * 1440 FullScreen {_isFullScreen}");
                    break;
                case 3:
                    // 1920 * 1080
                    _width = 1920;
                    _height = 1080;
                    Debug.Log($"Set Resolution 1920 * 1080 FullScreen {_isFullScreen}");
                    break;
            }

            PerformSetResolution();
        }

        private void PerformSetResolution()
        {
            PlayerPrefs.SetInt("FullScreen", _isFullScreen ? 1 : 0);
            PlayerPrefs.SetInt("ResolutionOption", _resolutionOption);
            PlayerPrefs.SetInt("ScreenWidth", _width);
            PlayerPrefs.SetInt("ScreenHeight", _height);
            if (_isFullScreen)
            {
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                Screen.SetResolution(_width, _height, true);
            }
            else
            {
                Screen.fullScreenMode = FullScreenMode.Windowed;
                Screen.SetResolution(_width, _height, false);
            }
        }
    }
}