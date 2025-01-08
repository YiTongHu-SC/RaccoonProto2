using System;
using Raccoon.Core;
using Raccoon.Singletons;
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
            _isFullScreen = GameData.Instance.SaveManager.Load<bool>(RaccoonSaveData.FullScreen, true);
            _resolutionOption = GameData.Instance.SaveManager.Load<int>(RaccoonSaveData.ResolutionOption, 0);
            Debug.Log($"Load _resolutionOption : {_resolutionOption}");
            if (_resolutionOption == 0)
            {
                _width = Screen.currentResolution.width;
                _height = Screen.currentResolution.height;
            }
            else
            {
                _width = GameData.Instance.SaveManager.Load<int>(RaccoonSaveData.ScreenWidth);
                _height = GameData.Instance.SaveManager.Load<int>(RaccoonSaveData.ScreenHeight);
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
            if (_resolutionOption == 0)
            {
                _width = _isFullScreen ? GameConfig.Instance.DefaultScreenSize.x : Screen.currentResolution.width;
                _height = _isFullScreen ? GameConfig.Instance.DefaultScreenSize.y : Screen.currentResolution.height;
            }
            else
            {
                _resolutionOption -= 1;
                if (_isFullScreen)
                {
                    _width = GameConfig.Instance.ScreenSizes[_resolutionOption].x;
                    _height = GameConfig.Instance.ScreenSizes[_resolutionOption].y;
                }
                else
                {
                    _width = Mathf.Min(GameConfig.Instance.ScreenSizes[_resolutionOption].x,
                        Screen.currentResolution.width);
                    _height = Mathf.Min(GameConfig.Instance.ScreenSizes[_resolutionOption].y,
                        Screen.currentResolution.height);
                }
            }

            Debug.Log($"Set {_resolutionOption} {_width},{_height} FullScreen {_isFullScreen}");
            PerformSetResolution();
        }

        private void PerformSetResolution()
        {
            GameData.Instance.SaveManager.Save(RaccoonSaveData.FullScreen, _isFullScreen);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.ResolutionOption, _resolutionOption);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenWidth, _width);
            GameData.Instance.SaveManager.Save(RaccoonSaveData.ScreenHeight, _height);
            if (_isFullScreen)
            {
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                Screen.SetResolution(_width, _height, true);
                Debug.Log($"Set Resolution {_width},{_height} FullScreen {_isFullScreen}");
            }
            else
            {
                Screen.fullScreenMode = FullScreenMode.Windowed;
                Screen.SetResolution(_width, _height, false);
            }
        }
    }
}