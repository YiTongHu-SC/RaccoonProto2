using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public interface IInputHandler
    {
        public void Initialize();
        public void Subscribe(PlayerInputAction action, Action<InputAction.CallbackContext> callback);
        public void Subscribe(PlayerInputAction action, Action<Vector2> callback);
        public void Subscribe(PlayerInputAction action, Action<float> callback);
        public void Subscribe(PlayerInputAction action, Action callback);
        public Vector2 MousePosition { get; }
        public bool CheckIsPointOverUI();
        public void Tick(float deltaTime);
    }
}