using System;
using UnityEngine;

namespace Raccoon.Core
{
    public class InputManager : MonoBehaviour
    {
        public Vector2 Move { get; set; }

        public void Update()
        {
            Move = Vector2.zero;

            if (Input.GetKey(KeyCode.W))
            {
                Move += Vector2.up;
            }

            if (Input.GetKey(KeyCode.A))
            {
                Move += Vector2.left;
            }

            if (Input.GetKey(KeyCode.S))
            {
                Move += Vector2.down;
            }

            if (Input.GetKey(KeyCode.D))
            {
                Move += Vector2.right;
            }

            Move.Normalize();
        }
    }
}