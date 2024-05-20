using Lean.Pool;
using UnityEngine;

namespace Raccoon.Core
{

    public class BuildingItem : MonoBehaviour, IPoolable
    {
        private GameBuildingData _gameBuildingData;

        public void SetItemData(GameBuildingData gameBuildingData)
        {
            _gameBuildingData = gameBuildingData;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }
    }
}