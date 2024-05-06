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
        public bool OnWork;
        public Vector2 HeroPos => GameData.Instance.Hero.Position;
        public Vector2 WorkPos => GameData.Instance.CurrentWorkable.Position;
        public Vector2 HeroDir => (GameData.Instance.Hero.Position - Owner.Position).normalized;
        public Vector2 WorkDir => (GameData.Instance.CurrentWorkable.Position - Owner.Position).normalized;

        private void Awake()
        {
            Owner = GetComponent<AbstractPawn>();
        }

        private void Start()
        {
            OnWork = false;
        }

        public bool CheckHasWorkable()
        {
            foreach (var workAble in GameData.Instance.WorkAbleObjects)
            {
                if (workAble.IsActive && workAble.IsWorkAble)
                {
                    GameData.Instance.CurrentWorkable = workAble;
                    return true;
                }
            }

            return false;
        }

        public void FindCampFire()
        {
            GameData.Instance.CurrentWorkable = GameData.Instance.CampFire;
        }
    }
}