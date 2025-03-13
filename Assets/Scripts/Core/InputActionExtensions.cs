using System;
using UnityEngine.InputSystem;

namespace Core
{
    public static class InputActionExtensions
    {
        // 订阅 performed 事件
        public static void SubscribePerformed(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.performed += callback;
        }

        // 取消订阅 performed 事件
        public static void UnsubscribePerformed(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.performed -= callback;
        }

        // 订阅 started 事件
        public static void SubscribeStarted(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.started += callback;
        }

        // 取消订阅 started 事件
        public static void UnsubscribeStarted(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.started -= callback;
        }

        // 订阅 canceled 事件
        public static void SubscribeCanceled(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.canceled += callback;
        }

        // 取消订阅 canceled 事件
        public static void UnsubscribeCanceled(this InputAction action, Action<InputAction.CallbackContext> callback)
        {
            action.canceled -= callback;
        }
    }
}