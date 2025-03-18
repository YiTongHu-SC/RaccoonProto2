using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public interface IInputHandler
    {
        public void Initialize();
        public void Subscribe(PlayerInputAction action, Action<InputAction.CallbackContext> callback);
        public void Unsubscribe(Action<InputAction.CallbackContext> callback);
        public Vector2 MousePosition { get; }
        public bool CheckIsPointOverUI();
    }
}