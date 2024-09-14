using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200015 : MonoBehaviour, IBuildingSetter
    {
        private ClickAddCoinsComponent _component;

        private void Awake()
        {
            TryGetComponent(out _component);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _component.AddCoins = parameters.Parameter0;
        }
    }
}