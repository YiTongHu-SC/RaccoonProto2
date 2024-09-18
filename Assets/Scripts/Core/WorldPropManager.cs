using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorldPropManager : MonoBehaviour
    {
        private List<IPropController> _propControllers;

        private void Awake()
        {
            _propControllers = GetComponents<IPropController>().ToList();
        }

        private void Start()
        {
            GameData.Instance.WorldPropManager = this;
            foreach (var controller in _propControllers)
            {
                controller.Init();
            }
        }

        public void Tick(float deltaTime)
        {
            foreach (var controller in _propControllers)
            {
                controller.Tick(deltaTime);
            }
        }
    }
}