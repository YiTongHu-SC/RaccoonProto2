using System;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Ability
{
    public abstract class PawnComponent : MonoBehaviour
    {
        public Pawn Owner { get; private set; }
        public bool IsEnabled { get; protected set; }
        public Animator Animator;

        protected virtual void Awake()
        {
        }

        public virtual void SetOwner(Pawn pawn)
        {
            Owner = pawn;
        }

        public virtual void Init()
        {
            IsEnabled = true;
        }

        public abstract void HandleInput();
        public abstract void Tick(float deltaTime);

        public abstract void FixedTick(float deltaTime);

        public virtual void ResetComponent()
        {
            IsEnabled = true;
        }

        public virtual void OnPlace()
        {
        }

        public virtual void OnTriggerPawn()
        {
        }

        public virtual void OnTriggerClick()
        {
        }
    }
}