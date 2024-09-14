using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200016 : MonoBehaviour, IBuildingSetter
    {
        private AddScopeComponent _component;

        private void Awake()
        {
            TryGetComponent(out _component);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _component.Addon = parameters.Parameter0;
        }
    }
}