using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class AnimalComponent : CharacterComponent
    {
        public override void OnTriggerPawn()
        {
            base.OnTriggerPawn();
            GameEvent.Instance.UpdateTouchAnimalEvent.RaiseEvent();
            CharacterOwner.TriggerBounce();
            // TODO: 动物叫声
        }
    }
}