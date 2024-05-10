using UnityEngine;

namespace Raccoon.Core
{
    public class PlayerInput : InputManager
    {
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

            Work = false;
            if (Input.GetKeyDown(KeyCode.E))
            {
                Work = true;
            }
        }
    }
}