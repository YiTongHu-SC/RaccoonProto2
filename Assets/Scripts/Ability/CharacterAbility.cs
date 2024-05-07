using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Ability
{
    public abstract class CharacterAbility : MonoBehaviour
    {
        public Character Owner { get; private set; }

        public void SetOwner(Character character)
        {
            Owner = character;
        }

        public abstract void Init();
        public abstract void HandleInput();
        public abstract void Tick(float deltaTime);

        public abstract void FixedTick(float deltaTime);
    }
}