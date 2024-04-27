using UnityEngine;

namespace Raccoon
{
    public class SystemInputManager : InputManager
    {
        protected override void Update()
        {
            base.Update();
            Attack = false;
            if (Input.GetKey(KeyCode.E))
            {
                Attack = true;
            }

            Pick = false;
            if (Input.GetKey(KeyCode.Space))
            {
                Pick = true;
            }

            PrimaryMovement = Vector2.zero;
            if (Input.GetKey(KeyCode.A))
            {
                PrimaryMovement += Vector2.left;
            }

            if (Input.GetKey(KeyCode.D))
            {
                PrimaryMovement += Vector2.right;
            }

            if (Input.GetKey(KeyCode.W))
            {
                PrimaryMovement += Vector2.up;
            }

            if (Input.GetKey(KeyCode.S))
            {
                PrimaryMovement += Vector2.down;
            }
        }
    }
}