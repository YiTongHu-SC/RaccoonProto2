using System;
using Raccoon.Core;
using UnityEngine;

namespace Raccoon.Ability
{
    public abstract class PawnComponent : MonoBehaviour
    {
        protected Pawn Owner { get; private set; }
        protected bool IsEnabled { get; set; }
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

        public virtual void HandleInput()
        {
        }

        public virtual void Tick(float deltaTime)
        {
        }

        public virtual void FixedTick(float deltaTime)
        {
        }

        protected virtual void ResetComponent()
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

        public virtual void OnDespawn()
        {
        }

        public virtual void OnRefresh()
        {
            
        }
    }
}