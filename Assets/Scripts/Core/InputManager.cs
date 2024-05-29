using System;
using UnityEngine;

namespace Raccoon.Core
{
    public enum InputMode
    {
        None,
        Player,
        Game
    }

    public class InputManager : MonoBehaviour
    {
        public Vector2 Move;
        public bool Work;
        public Placeable CurrentPlaceable { get; protected set; }
        public InputWorkStatus InputWorkStatus { get; set; }
        public WorkState CurrentWorkState => CurrentPlaceable.WorkState;
        public Pawn Owner { get; set; }
    }
}