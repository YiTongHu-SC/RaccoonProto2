using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class BuildingSetter200020 : MonoBehaviour, IBuildingSetter
    {
        private RefuseWell _refuseWell;

        private void Awake()
        {
            TryGetComponent(out _refuseWell);
        }

        public void SetBuilding(int itemId)
        {
            var parameters = GameData.Instance.ItemDataManager.GetBuildingParameter(itemId);
            _refuseWell.RefuseRate = 0.01f * parameters.Parameter0;
        }
    }
}