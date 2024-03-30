using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Matrix;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    [SelectionBase]
    [RequireComponent(typeof(PawnController))]
    public class Hero : MonoBehaviour
    {
        private HeroAbility[] _abilities;
        public PawnController Controller { get; private set; }

        private void Awake()
        {
            Controller = GetComponent<PawnController>();
            _abilities = GetComponents<HeroAbility>();
        }

        public void Initialize()
        {
            for (int i = 0; i < _abilities.Length; i++)
            {
                _abilities[i].SetInputManager(GameData.Instance.InputManager);
            }

            foreach (var ability in _abilities)
            {
                ability.Initialization();
                ability.ResetInput();
            }
        }

        private void Update()
        {
            foreach (var ability in _abilities)
            {
                ability.InternalHandleInput();
                ability.ProcessAbility();
            }
        }

        private void FixedUpdate()
        {
            foreach (var ability in _abilities)
            {
                ability.FixedProcessAbility();
            }
        }
    }
}