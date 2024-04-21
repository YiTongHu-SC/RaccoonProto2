using Matrix;
using Matrix.Events;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameEvent", menuName = "Singleton/GameEvent", order = 0)]
    public class GameEvent : SingletonScriptableObject<GameEvent>
    {
        public VoidEventChannelSo GetItemEvent;
        public IntEventChannelSo AddItemDataEvent;
        public FloatEventChannelSo UpdateHungerEvent;
        public FloatEventChannelSo UpdateHealthEvent;

        public VoidEventChannelSo OnPointerExitEvent;
        public VoidEventChannelSo OnPointerEnterEvent;
        public VoidEventChannelSo OnPointerMoveEvent;
        public VoidEventChannelSo OnPointerHoldEvent;
        public VoidEventChannelSo OnPointerFreeEvent;

        public override void Init()
        {
        }
    }
}