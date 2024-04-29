using System;
using Core;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class AIInputManager : InputManager
    {
        private AbstractPawn Owner;

        private void Awake()
        {
            Owner = GetComponent<AbstractPawn>();
        }

        public Vector2 HeroDir => (GameData.Instance.Hero.Position - Owner.Position).normalized;
    }
}