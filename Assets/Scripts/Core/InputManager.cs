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
        public Vector2 Move;
        public bool Work;
        public Work CurrentWork { get; protected set; }
        public Pawn Owner { get; set; }
    }
}