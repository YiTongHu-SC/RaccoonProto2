using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200003 : MonoBehaviour, IBuildingSetter
    {
        private Piggy _piggy;

        private void Awake()
        {
            TryGetComponent(out _piggy);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _piggy.FullCoins = parameters.Parameter1;
            _piggy.HarvestDuration = (float)parameters.Parameter1 / parameters.Parameter0;
        }
    }
}