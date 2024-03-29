using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon
{
    public class InputManager : MonoBehaviour
    {
        private void Awake()
        {
            GameEvent.Instance.Init();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                GameEvent.Instance.GetItemEvent.RaiseEvent();
            }
        }
    }
}