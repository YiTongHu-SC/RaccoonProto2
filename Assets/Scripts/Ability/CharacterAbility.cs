using System;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Ability
{
    public abstract class CharacterAbility : MonoBehaviour
    {
        public Character Owner { get; private set; }
        public bool IsEnabled { get; protected set; }
        public Animator Animator;

        public void SetOwner(Character character)
        {
            Owner = character;
        }

        public virtual void Init()
        {
            IsEnabled = true;
        }

        public abstract void HandleInput();
        public abstract void Tick(float deltaTime);

        public abstract void FixedTick(float deltaTime);

        public virtual void ResetAbility()
        {
            IsEnabled = true;
        }
    }
}