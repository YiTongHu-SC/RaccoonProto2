using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200012 : MonoBehaviour, IBuildingSetter
    {
        private WaterWell _waterWell;

        private void Awake()
        {
            TryGetComponent(out _waterWell);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _waterWell.CoolDown = parameters.Parameter0 * 60;
        }
    }
}