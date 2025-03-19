using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Core;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public class MobileInputAdapter : IInputHandler
    {
        private InputActionMap _actionMap;
        private InputAction _selectAction;
        private InputAction _gameDebugAction;
        private InputAction _releaseAction;
        private InputAction _secondaryPressAction;
        private InputAction _secondaryReleaseAction;
        private InputAction _returnAction;
        private InputAction _turnLeftItem1Action;
        private InputAction _turnRightItem1Action;
        private InputAction _turnLeftItem2Action;
        private InputAction _turnRightItem2Action;
        private InputAction _chooseItemAction;
        private Action<Vector2> _startMoveMapAction;
        private Action<Vector2> _updateMoveMapAction;
        private InputAction _closeUI;
        private InputAction _pointAction1;
        private InputAction _pointAction2;
        private InputAction _point2Press;
        private InputAction _point2Release;
        private Action<float> _zoomAction;
        private float _zoomPointInterval;
        private Action _cancelItemAction;
        private bool IsOnZoom { get; set; }

        public Vector2 MousePosition => Touchscreen.current.primaryTouch.position.ReadValue();
        private const float ZoomSpeed = 0.003f;

        /// <summary>
        /// 手动打射线检测是否点击了UI，代替EventSystem.current.IsPointerOverGameObject()
        /// </summary>
        /// <returns></returns>
        public bool CheckIsPointOverUI()
        {
            var eventData = new PointerEventData(EventSystem.current)
            {
                position = MousePosition
            };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            // 过滤有效UI（如忽略透明区域）
            return results.Count > 0 && results.Any(r => r.gameObject.layer == LayerMask.NameToLayer("UI"));
        }

        public void Tick(float deltaTime)
        {
            if (IsOnZoom)
            {
                ZoomUpdate();
            }
        }

        public void Initialize()
        {
            _actionMap = InputSystem.actions.FindActionMap("Mobile");
            Assert.IsNotNull(_actionMap, "Mobile action map not found");
            _pointAction1 = _actionMap.FindAction("Point1");
            _pointAction2 = _actionMap.FindAction("Point2");
            _point2Press = _actionMap.FindAction("Point2Press");
            _point2Release = _actionMap.FindAction("Point2Release");
            _selectAction = _actionMap.FindAction("Select");
            _gameDebugAction = _actionMap.FindAction("GameDebug");
            _releaseAction = _actionMap.FindAction("Release");
            _secondaryPressAction = _actionMap.FindAction("SecondaryPressDown");
            _secondaryReleaseAction = _actionMap.FindAction("SecondaryReleaseUp");
            _returnAction = _actionMap.FindAction("ReturnAction");
            _closeUI = _actionMap.FindAction("CloseUI");
            _point2Press.performed += ZoomStart;
            _point2Release.performed += ZoomEnd;
        }

        public void Subscribe(PlayerInputAction action, Action callback)
        {
            Debug.Log($"Subscribe {action}");
            switch (action)
            {
                case PlayerInputAction.EndMoveMap:
                    _point2Release.performed += context => callback();
                    break;
                case PlayerInputAction.CancelSelectItem:
                    _cancelItemAction += callback;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

        public void Subscribe(PlayerInputAction action, Action<Vector2> callback)
        {
            Debug.Log($"Subscribe {action}");
            switch (action)
            {
                case PlayerInputAction.StartMoveMap:
                    _startMoveMapAction += callback;
                    break;
                case PlayerInputAction.MoveMap:
                    _updateMoveMapAction += callback;
                    break;
            }
        }

        public void Subscribe(PlayerInputAction action, Action<float> callback)
        {
            Debug.Log($"Subscribe {action}");
            switch (action)
            {
                case PlayerInputAction.Zoom:
                    _zoomAction += callback;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

        public void Subscribe(PlayerInputAction action, Action<InputAction.CallbackContext> callback)
        {
            Debug.Log($"Subscribe {action}");
            switch (action)
            {
                case PlayerInputAction.Select:
                    _selectAction.performed += callback;
                    break;
                case PlayerInputAction.GameDebug:
                    _gameDebugAction.performed += callback;
                    break;
                case PlayerInputAction.Release:
                    _releaseAction.performed += callback;
                    break;
                case PlayerInputAction.SecondaryPressDown:
                    _secondaryPressAction.performed += callback;
                    break;
                case PlayerInputAction.SecondaryReleaseUp:
                    _secondaryReleaseAction.performed += callback;
                    break;
                case PlayerInputAction.ReturnAction:
                    _returnAction.performed += callback;
                    break;
                case PlayerInputAction.TurnLeftItem1:
                    // _turnLeftItem1Action.performed += callback;
                    break;
                case PlayerInputAction.TurnRightItem1:
                    // _turnRightItem1Action.performed += callback;
                    break;
                case PlayerInputAction.TurnLeftItem2:
                    // _turnLeftItem2Action.performed += callback;
                    break;
                case PlayerInputAction.TurnRightItem2:
                    // _turnRightItem2Action.performed += callback;
                    break;
                case PlayerInputAction.ChooseItem:
                    // _chooseItemAction.performed += callback;
                    break;
                case PlayerInputAction.Zoom:
                    // _zoomAction.performed += callback;
                    break;
                case PlayerInputAction.CenterMap:
                    // _startMoveMapAction.performed += callback;
                    break;
                case PlayerInputAction.CloseUI:
                    _closeUI.performed += callback;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

        private void ZoomStart(InputAction.CallbackContext callbackContext)
        {
            _cancelItemAction?.Invoke();
            IsOnZoom = true;
            var point1 = _pointAction1.ReadValue<Vector2>();
            var point2 = _pointAction2.ReadValue<Vector2>();
            _zoomPointInterval = (point1 - point2).magnitude;
            // 移动地图
            var center = 0.5f * (point1 + point2);
            _startMoveMapAction?.Invoke(center);
        }

        private void ZoomEnd(InputAction.CallbackContext callbackContext)
        {
            IsOnZoom = false;
        }

        private void ZoomUpdate()
        {
            var point1 = _pointAction1.ReadValue<Vector2>();
            var point2 = _pointAction2.ReadValue<Vector2>();
            var zoomPointIntervalNew = (point1 - point2).magnitude;
            var delta = zoomPointIntervalNew - _zoomPointInterval;
            var center = 0.5f * (point1 + point2);
            _updateMoveMapAction?.Invoke(center);
            if (Mathf.Abs(delta) > RaccoonMath.Epsilon)
            {
                _zoomPointInterval = zoomPointIntervalNew;
                _zoomAction?.Invoke(-ZoomSpeed * delta);
            }
        }
    }
}