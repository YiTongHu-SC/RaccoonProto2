using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public abstract class InputManager : MonoBehaviour
    {
        public bool Pick { get; set; }
        public bool Attack { get; set; }
        public bool Work { get; set; }
        public Vector2 PrimaryMovement { get; set; }

        protected virtual void Update()
        {
        }
    }
}