using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200019 : MonoBehaviour, IBuildingSetter
    {
        private WaterDerrick _waterDerrick;

        private void Awake()
        {
            TryGetComponent(out _waterDerrick);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _waterDerrick.SpeedUp = 0.01f * parameters.Parameter0;
        }
    }
}