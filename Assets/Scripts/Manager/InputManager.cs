using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class InputManager : MonoBehaviour
    {
        public bool Pick;
        public bool Attack;
        public Vector2 PrimaryMovement { get; set; }

        private void OnEnable()
        {
            GameData.Instance.RegisterInputManager(this);
        }

        private void Update()
        {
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

            if (Input.GetKeyDown(KeyCode.G))
            {
                // debug get item
#if UNITY_EDITOR
                GameEvent.Instance.GetItemEvent.RaiseEvent();
#endif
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