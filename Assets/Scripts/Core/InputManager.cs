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
        public Building CurrentBuilding { get; protected set; }
        public InputWorkStatus InputWorkStatus { get; set; }
        public WorkState CurrentWorkState => CurrentBuilding.WorkState;
        public Pawn Owner { get; set; }
    }
}