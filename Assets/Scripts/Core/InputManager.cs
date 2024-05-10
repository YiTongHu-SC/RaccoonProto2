using System;
using UnityEngine;

namespace Raccoon.Core
{
    public enum InputMode
    {
        Player,
        Game
    }

    public class InputManager : MonoBehaviour
    {
        public Vector2 Move { get; set; }
        public bool Work { get; set; }
    }
}