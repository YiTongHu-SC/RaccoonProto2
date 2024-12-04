using Raccoon.Core;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Ability
{
    public class AnimalComponent : CharacterComponent
    {
        public override void OnTriggerPawn(Pawn origin)
        {
            base.OnTriggerPawn(origin);
            GameEvent.Instance.UpdateTouchAnimalEvent.RaiseEvent();
            CharacterOwner.TriggerBounce();
            GameEvent.Instance.OnClickAnimalEvent.RaiseEvent();
            GameData.Instance.SpawnAnimalBark(Owner.Position);
        }
    }
}