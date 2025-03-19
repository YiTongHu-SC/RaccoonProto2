using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public class DesktopInputAdapter : IInputHandler
    {
        private InputActionMap _actionMap;
        private InputAction _pointAction;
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
        private InputAction _zoomAction;
        private InputAction _centerMapAction;
        private InputAction _closeUI;
        private InputAction _moveAction;
        private InputAction _startMoveMapAction;
        private InputAction _endMoveMapAction;
        private Action<Vector2> _updateMoveMapAction;
        public Vector2 MousePosition => _pointAction.ReadValue<Vector2>();
        private bool IsOnMoveMap { get; set; }

        public void Initialize()
        {
            _actionMap = InputSystem.actions.FindActionMap("Desktop");
            Assert.IsNotNull(_actionMap, "Desktop action map not found");
            _pointAction = _actionMap.FindAction("Point");
            _selectAction = _actionMap.FindAction("Select");
            _gameDebugAction = _actionMap.FindAction("GameDebug");
            _releaseAction = _actionMap.FindAction("Release");
            _secondaryPressAction = _actionMap.FindAction("SecondaryPressDown");
            _secondaryReleaseAction = _actionMap.FindAction("SecondaryReleaseUp");
            _returnAction = _actionMap.FindAction("ReturnAction");
            _turnLeftItem1Action = _actionMap.FindAction("TurnLeftItem1");
            _turnRightItem1Action = _actionMap.FindAction("TurnRightItem1");
            _turnLeftItem2Action = _actionMap.FindAction("TurnLeftItem2");
            _turnRightItem2Action = _actionMap.FindAction("TurnRightItem2");
            _chooseItemAction = _actionMap.FindAction("ChooseItem");
            _zoomAction = _actionMap.FindAction("Zoom");
            _centerMapAction = _actionMap.FindAction("CenterMap");
            _closeUI = _actionMap.FindAction("CloseUI");
            _startMoveMapAction = _actionMap.FindAction("StartMoveMap");
            _endMoveMapAction = _actionMap.FindAction("EndMoveMap");
            _startMoveMapAction.performed += StartMoveMap;
            _endMoveMapAction.performed += EndMoveMap;
        }

        private void EndMoveMap(InputAction.CallbackContext obj)
        {
            IsOnMoveMap = false;
        }

        private void StartMoveMap(InputAction.CallbackContext obj)
        {
            IsOnMoveMap = true;
        }

        public void Subscribe(PlayerInputAction action, Action callback)
        {
            switch (action)
            {
                case PlayerInputAction.EndMoveMap:
                    _endMoveMapAction.performed += context => callback();
                    break;
            }
        }

        public void Subscribe(PlayerInputAction action, Action<Vector2> callback)
        {
            switch (action)
            {
                case PlayerInputAction.StartMoveMap:
                    _startMoveMapAction.performed += context => callback(MousePosition);
                    break;
                case PlayerInputAction.MoveMap:
                    _updateMoveMapAction += callback;
                    break;
            }
        }

        public void Subscribe(PlayerInputAction action, Action<float> callback)
        {
            switch (action)
            {
                case PlayerInputAction.Zoom:
                    _zoomAction.performed += context => callback(context.ReadValue<Vector2>().y);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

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
            if (IsOnMoveMap)
            {
                _updateMoveMapAction?.Invoke(MousePosition);
            }
        }

        public void Subscribe(PlayerInputAction action, Action<InputAction.CallbackContext> callback)
        {
            switch (action)
            {
                case PlayerInputAction.Select:
                    Debug.Log("Subscribe Select");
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
                    _turnLeftItem1Action.performed += callback;
                    break;
                case PlayerInputAction.TurnRightItem1:
                    _turnRightItem1Action.performed += callback;
                    break;
                case PlayerInputAction.TurnLeftItem2:
                    _turnLeftItem2Action.performed += callback;
                    break;
                case PlayerInputAction.TurnRightItem2:
                    _turnRightItem2Action.performed += callback;
                    break;
                case PlayerInputAction.ChooseItem:
                    _chooseItemAction.performed += callback;
                    break;
                case PlayerInputAction.Zoom:
                    _zoomAction.performed += callback;
                    break;
                case PlayerInputAction.CenterMap:
                    _centerMapAction.performed += callback;
                    break;
                case PlayerInputAction.CloseUI:
                    _closeUI.performed += callback;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }
    }
}