using System;
using System.Collections.Generic;
using System.Linq;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorldPropData
    {
        public RainPropsData RainPropsData;
    }

    public class WorldPropManager : MonoBehaviour
    {
        public RainProps RainProps => _rainProps;
        private RainProps _rainProps;
        private List<IPropController> _propControllers;

        private void Awake()
        {
            _propControllers = GetComponents<IPropController>().ToList();
            _rainProps = GetComponent<RainProps>();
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

        public WorldPropData GetSavingData()
        {
            return new WorldPropData()
            {
                RainPropsData = _rainProps.GetSavingData()
            };
        }

        public void LoadSavingData(WorldPropData worldPropData)
        {
            if (worldPropData.RainPropsData != null)
            {
                _rainProps.LoadSavingData(worldPropData.RainPropsData);
            }
        }
    }
}