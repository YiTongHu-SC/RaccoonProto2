using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Core.Input
{
    public static class InputRouter
    {
        private static IInputHandler _currentAdapter;

        public static void SetAdapter(IInputHandler adapter)
        {
            _currentAdapter = adapter;
        }

        public static void RegisterAction(PlayerInputAction action, UnityAction<InputAction.CallbackContext> execute)
        {
            _currentAdapter.Subscribe(action, context => execute(context));
        }
    }
}