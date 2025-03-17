using System;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public class MobileInputAdapter : IInputHandler
    {
        private InputActionMap _actionMap;
        private IInputHandler _inputHandlerImplementation;
        private InputAction _pointAction;
        private InputAction _selectAction;
        private InputAction _releaseAction;
        private InputAction _gameDebugAction;

        public Vector2 MousePosition => _pointAction.ReadValue<Vector2>();

        public void Initialize()
        {
            _actionMap = InputSystem.actions.FindActionMap("Mobile");
            Assert.IsNotNull(_actionMap, "Desktop action map not found");
            _pointAction = _actionMap.FindAction("Point");
            _selectAction = _actionMap.FindAction("Select");
            _releaseAction = _actionMap.FindAction("Release");
            // _gameDebugAction = _actionMap.FindAction("GameDebug");
        }

        public void Subscribe(PlayerInputAction action, Action<InputAction.CallbackContext> callback)
        {
            switch (action)
            {
                case PlayerInputAction.Release:
                    _releaseAction.performed += callback;
                    break;
                case PlayerInputAction.Select:
                    _selectAction.performed += callback;
                    break;
                case PlayerInputAction.GameDebug:
                    // _gameDebugAction.performed += callback;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, null);
            }
        }

        public void Unsubscribe(Action<InputAction.CallbackContext> callback)
        {
            throw new NotImplementedException();
        }
    }
}