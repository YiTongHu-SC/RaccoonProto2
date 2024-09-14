using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200008 : MonoBehaviour, IBuildingSetter
    {
        private MultiplierWorkSpeedUpComponent _component;

        private void Awake()
        {
            TryGetComponent(out _component);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _component.Multiplier = 0.01f * parameters.Parameter0;
        }
    }
}