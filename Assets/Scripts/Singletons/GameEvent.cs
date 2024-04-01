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

        public override void Init()
        {
        }
    }
}