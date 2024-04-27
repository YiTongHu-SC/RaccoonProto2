using System;
using Core;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class AIInputManager : InputManager
    {
        private Pawn Owner;

        private void Awake()
        {
            Owner = GetComponent<Pawn>();
        }

        public Vector2 HeroDir => (GameData.Instance.Hero.Position - Owner.Position).normalized;
    }
}